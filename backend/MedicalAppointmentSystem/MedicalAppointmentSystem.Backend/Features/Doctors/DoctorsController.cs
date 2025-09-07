using Microsoft.AspNetCore.Mvc;

namespace MedicalAppointmentSystem.Backend.Features.Doctors;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController(IServiceProvider sp) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<DoctorDto>>> Get()
    {
        var handler = ActivatorUtilities.CreateInstance<GetDoctorList.Handler>(sp);
        var result = await handler.HandleAsync();

        return Ok(result);
    }
}