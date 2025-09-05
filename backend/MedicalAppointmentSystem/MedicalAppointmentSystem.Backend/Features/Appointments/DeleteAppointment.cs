using MedicalAppointmentSystem.Backend.Errors.Exceptions;
using MedicalAppointmentSystem.Backend.Infrastructure.Data;

namespace MedicalAppointmentSystem.Backend.Features.Appointments;

public static class DeleteAppointment
{
    public class Handler(DatabaseContext context)
    {
        public async Task HandleAsync(int id)
        {
            var appointment = await context.Appointments.FindAsync(id) ?? throw new NotFoundException("Appointment not found");
            context.Appointments.Remove(appointment);
            await context.SaveChangesAsync();
        }
    }
}