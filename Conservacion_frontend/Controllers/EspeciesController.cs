using Conservacion_frontend.Models;
using Conservacion_frontend.Services;

namespace Conservacion_frontend.Controllers;

public sealed class EspeciesController(ApiConservationService servicio)
    : CrudController<Especie>(servicio, "Especies", "especies", "Especie", (registro, id) => registro.IdEspecie = id)
{
}
