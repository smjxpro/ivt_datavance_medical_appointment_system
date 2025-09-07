using MedicalAppointmentSystem.Backend.Domain.Types;
using Microsoft.AspNetCore.Mvc;

namespace MedicalAppointmentSystem.Backend.Features.Appointments;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController(IServiceProvider sp) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedList<AppointmentDto>>> Get([FromQuery] GetAppointmentPage.GetAppointmentPageRequestDto dto)
    {
        var handler = ActivatorUtilities.CreateInstance<GetAppointmentPage.Handler>(sp);
        var result = await handler.HandleAsync(dto);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AppointmentDto>> Get(int id)
    {
        var handler = ActivatorUtilities.CreateInstance<GetAppointmentById.Handler>(sp);
        var result = await handler.HandleAsync(id);

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> Post([FromBody] CreateAppointment.CreateAppointmentRequestDto dto)
    {
        var handler = ActivatorUtilities.CreateInstance<CreateAppointment.Handler>(sp);
        var result = await handler.HandleAsync(dto);

        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AppointmentDto>> Put(int id, [FromBody] AppointmentDto dto)
    {
        var handler = ActivatorUtilities.CreateInstance<UpdateAppointment.Handler>(sp);

        foreach(var prescriptionDetail in dto.PrescriptionDetails) {
            System.Console.WriteLine("************ prescriptionDetail", prescriptionDetail.StartDate.ToString());
        }
        var result = await handler.HandleAsync(id, dto);

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var handler = ActivatorUtilities.CreateInstance<DeleteAppointment.Handler>(sp);
        await handler.HandleAsync(id);

        return NoContent();
    }

}