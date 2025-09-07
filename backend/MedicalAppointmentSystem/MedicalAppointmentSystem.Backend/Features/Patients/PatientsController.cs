using Microsoft.AspNetCore.Mvc;

namespace MedicalAppointmentSystem.Backend.Features.Patients;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IServiceProvider sp) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PatientDto>>> Get()
    {
        var handler = ActivatorUtilities.CreateInstance<GetPatientList.Handler>(sp);
        var result = await handler.HandleAsync();

        return Ok(result);
    }
}