using Conservacion_frontend.Models;
using Conservacion_frontend.Services;

namespace Conservacion_frontend.Controllers;

public sealed class MonitoreosController(ApiConservationService servicio)
    : CrudController<MonitoreoAmbiental>(servicio, "Monitoreos", "monitoreos", "Monitoreo ambiental", (registro, id) => registro.IdMonitoreo = id)
{
}
