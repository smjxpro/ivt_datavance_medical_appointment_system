using MapsterMapper;
using MedicalAppointmentSystem.Backend.Domain.Entities;
using MedicalAppointmentSystem.Backend.Infrastructure.Data;

namespace MedicalAppointmentSystem.Backend.Features.Appointments;

public static class CreateAppointment
{
    public record CreateAppointmentRequestDto
    {
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public DateTime Date { get; set; }
        public VisitType VisitType { get; set; }

        public string Diagnosis { get; set; }

        public string Notes { get; set; }
        public List<PrescriptionDetailDto> PrescriptionDetails { get; set; }
    }

    public class Handler(DatabaseContext context, IMapper mapper)
    {
        public async Task<AppointmentDto> HandleAsync(CreateAppointmentRequestDto request)
        {
            var appointment = mapper.Map<Appointment>(request);
            appointment.Date = appointment.Date.ToUniversalTime();
            context.Appointments.Add(appointment);
            await context.SaveChangesAsync();
            return mapper.Map<AppointmentDto>(appointment);
        }
    }

}