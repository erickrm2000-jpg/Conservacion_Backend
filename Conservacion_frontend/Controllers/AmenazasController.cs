using Conservacion_frontend.Models;
using Conservacion_frontend.Services;

namespace Conservacion_frontend.Controllers;

public sealed class AmenazasController(ApiConservationService servicio)
    : CrudController<Amenaza>(servicio, "Amenazas", "amenazas", "Amenaza", (registro, id) => registro.IdAmenaza = id)
{
}
