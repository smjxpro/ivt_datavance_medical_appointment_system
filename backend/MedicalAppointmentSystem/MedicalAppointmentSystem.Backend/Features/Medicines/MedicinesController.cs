using Microsoft.AspNetCore.Mvc;

namespace MedicalAppointmentSystem.Backend.Features.Medicines;

[ApiController]
[Route("api/[controller]")]
public class MedicinesController(IServiceProvider sp) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MedicineDto>>> Get()
    {
        var handler = ActivatorUtilities.CreateInstance<GetMedicineList.Handler>(sp);
        var result = await handler.HandleAsync();

        return Ok(result);
    }
}