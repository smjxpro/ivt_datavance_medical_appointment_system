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
        public List<PrescriptionDetailDto> PrescriptionDetails { get; set; }
    }

    public class Handler(DatabaseContext context, IMapper mapper)
    {
        public async Task<AppointmentDto> HandleAsync(CreateAppointmentRequestDto request)
        {
            var appointment = new Appointment
            {
                DoctorId = request.DoctorId,
                PatientId = request.PatientId,
                Date = request.Date,
                VisitType = request.VisitType,
                PrescriptionDetails = mapper.Map<List<PrescriptionDetail>>(request.PrescriptionDetails)
            };

            context.Appointments.Add(appointment);
            await context.SaveChangesAsync();
            return mapper.Map<AppointmentDto>(appointment);
        }
    }

}