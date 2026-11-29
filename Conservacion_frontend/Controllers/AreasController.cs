using Conservacion_frontend.Models;
using Conservacion_frontend.Services;

namespace Conservacion_frontend.Controllers;

public sealed class AreasController(ApiConservationService servicio)
    : CrudController<AreaConservacion>(servicio, "Areas", "areas", "Área de conservación", (registro, id) => registro.IdArea = id)
{
}
