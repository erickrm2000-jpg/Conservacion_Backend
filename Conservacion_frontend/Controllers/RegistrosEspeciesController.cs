using Conservacion_frontend.Models;
using Conservacion_frontend.Services;

namespace Conservacion_frontend.Controllers;

public sealed class RegistrosEspeciesController(ApiConservationService servicio)
    : CrudController<RegistroEspecie>(servicio, "RegistrosEspecies", "registros-especies", "Registro de especie", (registro, id) => registro.IdRegistro = id)
{
}
