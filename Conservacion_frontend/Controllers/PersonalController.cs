using Conservacion_frontend.Models;
using Conservacion_frontend.Services;

namespace Conservacion_frontend.Controllers;

public sealed class PersonalController(ApiConservationService servicio)
    : CrudController<Personal>(servicio, "Personal", "personal", "Persona responsable", (registro, id) => registro.IdPersonal = id)
{
}
