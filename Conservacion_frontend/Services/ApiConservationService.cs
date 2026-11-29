using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Conservacion_frontend.Models;
using Microsoft.AspNetCore.Mvc;

namespace Conservacion_frontend.Services;

public sealed class ApiConservationService(
    IHttpClientFactory httpClientFactory,
    IHttpContextAccessor httpContextAccessor) : IConservationService
{
    internal const string TokenKey = "ConservacionApiToken";

    private HttpClient CreateClient()
    {
        var client = httpClientFactory.CreateClient("ConservacionAPI");
        var token = httpContextAccessor.HttpContext?.Session.GetString(TokenKey);
        if (!string.IsNullOrWhiteSpace(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return client;
    }

    public async Task<LoginResult?> LoginAsync(string usuario, string contrasena)
    {
        using var client = httpClientFactory.CreateClient("ConservacionAPI");
        using var response = await client.PostAsJsonAsync("api/auth/login", new { nombreUsuario = usuario, contrasena });
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return null;

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<LoginResult>();
        if (result is null || string.IsNullOrWhiteSpace(result.Token) || result.Expiracion.ToUniversalTime() <= DateTime.UtcNow)
            throw new HttpRequestException("La API devolvió una sesión inválida.");

        httpContextAccessor.HttpContext?.Session.SetString(TokenKey, result.Token);
        return result;
    }

    public void Logout() => httpContextAccessor.HttpContext?.Session.Clear();

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var areas = await GetAreasAsync();
        var especies = await GetEspeciesAsync();
        var personal = await GetPersonalAsync();
        var actividades = await GetAsync<ActividadConservacion>("actividades");
        CompletarActividades(actividades, areas, personal);
        var amenazas = await GetAsync<Amenaza>("amenazas");

        return new DashboardViewModel
        {
            TotalAreas = areas.Count,
            TotalEspecies = especies.Count,
            TotalPersonal = personal.Count,
            AmenazasActivas = amenazas.Count,
            ActividadesRecientes = actividades.OrderByDescending(a => a.FechaInicio).Take(3).ToList()
        };
    }

    public Task<IReadOnlyList<AreaConservacion>> GetAreasAsync() => GetAsync<AreaConservacion>("areas");
    public Task<IReadOnlyList<Especie>> GetEspeciesAsync() => GetAsync<Especie>("especies");
    public Task<IReadOnlyList<Personal>> GetPersonalAsync() => GetAsync<Personal>("personal");

    public async Task<IReadOnlyList<ActividadConservacion>> GetActividadesAsync()
    {
        var registros = await GetAsync<ActividadConservacion>("actividades");
        CompletarActividades(registros, await GetAreasAsync(), await GetPersonalAsync());
        return registros;
    }

    public async Task<IReadOnlyList<MonitoreoAmbiental>> GetMonitoreosAsync()
    {
        var registros = await GetAsync<MonitoreoAmbiental>("monitoreos");
        var areas = (await GetAreasAsync()).ToDictionary(x => x.IdArea, x => x.Nombre);
        foreach (var registro in registros)
            registro.Area = areas.GetValueOrDefault(registro.IdArea, $"Área #{registro.IdArea}");

        return registros;
    }

    public async Task<IReadOnlyList<Amenaza>> GetAmenazasAsync()
    {
        var registros = await GetAsync<Amenaza>("amenazas");
        var areas = (await GetAreasAsync()).ToDictionary(x => x.IdArea, x => x.Nombre);
        foreach (var registro in registros)
            registro.Area = areas.GetValueOrDefault(registro.IdArea, $"Área #{registro.IdArea}");

        return registros;
    }

    public async Task<IReadOnlyList<RegistroEspecie>> GetRegistrosEspeciesAsync()
    {
        var registros = await GetAsync<RegistroEspecie>("registros-especies");
        var areas = (await GetAreasAsync()).ToDictionary(x => x.IdArea, x => x.Nombre);
        var especies = (await GetEspeciesAsync()).ToDictionary(x => x.IdEspecie, x => x.NombreComun);
        foreach (var registro in registros)
        {
            registro.Area = areas.GetValueOrDefault(registro.IdArea, $"Área #{registro.IdArea}");
            registro.Especie = especies.GetValueOrDefault(registro.IdEspecie, $"Especie #{registro.IdEspecie}");
        }

        return registros;
    }

    public async Task<T?> ObtenerAsync<T>(string recurso, int id)
    {
        using var client = CreateClient();
        using var response = await client.GetAsync($"api/{recurso}/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return default;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public Task<IReadOnlyList<string>> InsertarAsync<T>(string recurso, T registro) =>
        EnviarAsync(HttpMethod.Post, $"api/{recurso}", JsonContent.Create(registro));

    public Task<IReadOnlyList<string>> ActualizarAsync<T>(string recurso, int id, T registro) =>
        EnviarAsync(HttpMethod.Put, $"api/{recurso}/{id}", JsonContent.Create(registro));

    public Task<IReadOnlyList<string>> EliminarAsync(string recurso, int id) =>
        EnviarAsync(HttpMethod.Delete, $"api/{recurso}/{id}", null);

    private async Task<IReadOnlyList<string>> EnviarAsync(HttpMethod metodo, string ruta, HttpContent? contenido)
    {
        using var client = CreateClient();
        using var request = new HttpRequestMessage(metodo, ruta) { Content = contenido };
        using var response = await client.SendAsync(request);
        if (response.IsSuccessStatusCode)
            return [];

        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Conflict or HttpStatusCode.NotFound)
        {
            if (response.Content.Headers.ContentType?.MediaType == "application/problem+json")
            {
                var problema = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
                if (problema?.Errors.Count > 0)
                    return problema.Errors.Values.SelectMany(x => x).ToList();

                return [problema?.Detail ?? "Revisá los datos del registro e intentá de nuevo."];
            }

            var mensaje = await response.Content.ReadAsStringAsync();
            return [string.IsNullOrWhiteSpace(mensaje) ? "La API rechazó la operación." : mensaje.Trim('"')];
        }

        response.EnsureSuccessStatusCode();
        return [];
    }

    private async Task<IReadOnlyList<T>> GetAsync<T>(string recurso)
    {
        using var client = CreateClient();
        return await client.GetFromJsonAsync<List<T>>($"api/{recurso}") ?? [];
    }

    private static void CompletarActividades(IEnumerable<ActividadConservacion> registros,
        IEnumerable<AreaConservacion> areas, IEnumerable<Personal> personal)
    {
        var nombresAreas = areas.ToDictionary(x => x.IdArea, x => x.Nombre);
        var nombresPersonal = personal.ToDictionary(x => x.IdPersonal, x => x.Nombre);
        foreach (var registro in registros)
        {
            registro.Area = nombresAreas.GetValueOrDefault(registro.IdArea, $"Área #{registro.IdArea}");
            registro.Responsable = nombresPersonal.GetValueOrDefault(registro.IdPersonal, $"Personal #{registro.IdPersonal}");
        }
    }
}
