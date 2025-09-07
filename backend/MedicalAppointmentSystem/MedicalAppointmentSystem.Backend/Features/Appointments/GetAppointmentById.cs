using MapsterMapper;
using MedicalAppointmentSystem.Backend.Errors.Exceptions;
using MedicalAppointmentSystem.Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MedicalAppointmentSystem.Backend.Features.Appointments;

public static class GetAppointmentById
{
    public class Handler(DatabaseContext context, IMapper mapper)
    {
        public async Task<AppointmentDto> HandleAsync(int id)
        {
            var appointment = await context.Appointments
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .Include(a => a.PrescriptionDetails)
            .ThenInclude(a => a.Medicine)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id) ?? throw new NotFoundException("Appointment not found");
            return mapper.Map<AppointmentDto>(appointment);
        }
    }
}