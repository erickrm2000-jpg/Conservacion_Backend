using Conservacion_frontend.Models;
using Conservacion_frontend.Services;

namespace Conservacion_frontend.Controllers;

public sealed class ActividadesController(ApiConservationService servicio)
    : CrudController<ActividadConservacion>(servicio, "Actividades", "actividades", "Actividad de conservación", (registro, id) => registro.IdActividad = id)
{
}
