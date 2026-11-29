using Conservacion_frontend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Conservacion_frontend.Controllers;

[Authorize(Roles = "Administrador")]
public abstract class CrudController<T>(
    ApiConservationService servicio, string modulo, string recurso, string titulo, Action<T, int> asignarId)
    : Controller where T : class, new()
{
    [HttpGet]
    public Task<IActionResult> Create() => MostrarFormularioAsync(new T(), null);

    [HttpPost]
    public async Task<IActionResult> Create(T registro)
    {
        asignarId(registro, 0);
        if (ModelState.IsValid)
        {
            var errores = await servicio.InsertarAsync(recurso, registro);
            if (errores.Count == 0)
                return VolverAlListado("Registro creado correctamente.");

            AgregarErrores(errores);
        }

        return await MostrarFormularioAsync(registro, null);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var registro = id > 0 ? await servicio.ObtenerAsync<T>(recurso, id) : null;
        if (registro is null)
            return NotFound();

        return await MostrarFormularioAsync(registro, id);
    }

    [HttpPost]
    public async Task<IActionResult> Edit([FromRoute] int id, T registro)
    {
        if (id <= 0)
            return NotFound();

        asignarId(registro, id);
        if (ModelState.IsValid)
        {
            var errores = await servicio.ActualizarAsync(recurso, id, registro);
            if (errores.Count == 0)
                return VolverAlListado("Registro actualizado correctamente.");

            AgregarErrores(errores);
        }

        return await MostrarFormularioAsync(registro, id);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var registro = id > 0 ? await servicio.ObtenerAsync<T>(recurso, id) : null;
        if (registro is null)
            return NotFound();

        return ConfirmarEliminacion(id);
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> EliminarConfirmado([FromRoute] int id)
    {
        if (id <= 0)
            return NotFound();

        var errores = await servicio.EliminarAsync(recurso, id);
        if (errores.Count == 0)
            return VolverAlListado("Registro eliminado correctamente.");

        AgregarErrores(errores);
        return ConfirmarEliminacion(id);
    }

    private IActionResult ConfirmarEliminacion(int id)
    {
        ViewData["Titulo"] = titulo;
        ViewData["Modulo"] = modulo;
        return View("~/Views/Crud/Delete.cshtml", id);
    }

    private async Task<IActionResult> MostrarFormularioAsync(T registro, int? id)
    {
        ViewData["Titulo"] = titulo;
        ViewData["Modulo"] = modulo;
        ViewData["Id"] = id;
        if (modulo is "Actividades" or "Amenazas" or "Monitoreos" or "RegistrosEspecies")
            ViewData["Areas"] = new SelectList(await servicio.GetAreasAsync(), "IdArea", "Nombre");

        if (modulo == "Actividades")
            ViewData["Personal"] = new SelectList(await servicio.GetPersonalAsync(), "IdPersonal", "Nombre");

        if (modulo == "RegistrosEspecies")
            ViewData["Especies"] = new SelectList(await servicio.GetEspeciesAsync(), "IdEspecie", "NombreComun");

        return View("~/Views/Crud/Create.cshtml", registro);
    }

    private IActionResult VolverAlListado(string mensaje)
    {
        TempData["Mensaje"] = mensaje;
        return RedirectToAction(modulo, "Catalog");
    }

    private void AgregarErrores(IEnumerable<string> errores)
    {
        foreach (var error in errores)
            ModelState.AddModelError(string.Empty, error);
    }
}
