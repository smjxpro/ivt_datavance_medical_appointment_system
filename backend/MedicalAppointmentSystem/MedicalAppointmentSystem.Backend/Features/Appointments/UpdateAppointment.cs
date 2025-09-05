using MapsterMapper;
using MedicalAppointmentSystem.Backend.Errors.Exceptions;
using MedicalAppointmentSystem.Backend.Infrastructure.Data;

namespace MedicalAppointmentSystem.Backend.Features.Appointments;

public static class UpdateAppointment
{
    public class Handler(DatabaseContext context, IMapper mapper)
    {
        public async Task<AppointmentDto> HandleAsync(int id, AppointmentDto dto)
        {
            var appointment = await context.Appointments.FindAsync(id) ?? throw new NotFoundException("Appointment not found");

            mapper.Map(dto, appointment);
            await context.SaveChangesAsync();
            return mapper.Map<AppointmentDto>(appointment);
        }
    }
}