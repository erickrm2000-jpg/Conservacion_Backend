using System.ComponentModel.DataAnnotations;
using Entidades = Conservacion.Entidades;

namespace Conservacion_frontend.Models;

public sealed class AreaConservacion : Entidades.AreaConservacion { }
public sealed class Especie : Entidades.Especie { }
public sealed class Personal : Entidades.Personal { }

public sealed class ActividadConservacion : Entidades.ActividadConservacion
{
    public string Area { get; set; } = string.Empty;
    public string Responsable { get; set; } = string.Empty;
}

public sealed class MonitoreoAmbiental : Entidades.MonitoreoAmbiental
{
    public string Area { get; set; } = string.Empty;
}

public sealed class Amenaza : Entidades.Amenaza
{
    public string Area { get; set; } = string.Empty;
}

public sealed class RegistroEspecie : Entidades.RegistroEspecie
{
    public string Area { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
}

public sealed class DashboardViewModel
{
    public int TotalAreas { get; set; }
    public int TotalEspecies { get; set; }
    public int TotalPersonal { get; set; }
    public int AmenazasActivas { get; set; }
    public IReadOnlyList<ActividadConservacion> ActividadesRecientes { get; set; } = [];
}

public sealed class LoginViewModel
{
    [Required, Display(Name = "Usuario")]
    public string Usuario { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Display(Name = "Contraseña")]
    public string Contrasena { get; set; } = string.Empty;
    public string? ReturnUrl { get; set; }
}

public sealed class LoginResult : Entidades.LoginRespuestaDTO { }
