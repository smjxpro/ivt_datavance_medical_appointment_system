using MapsterMapper;
using MedicalAppointmentSystem.Backend.Domain.Entities;
using MedicalAppointmentSystem.Backend.Errors.Exceptions;
using MedicalAppointmentSystem.Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MedicalAppointmentSystem.Backend.Features.Appointments;

public static class UpdateAppointment
{
    public class Handler(DatabaseContext context, IMapper mapper)
    {
        public async Task<AppointmentDto> HandleAsync(int id, AppointmentDto dto)
        {
            var appointment = await context.Appointments
            .Include(a => a.PrescriptionDetails)
            .FirstOrDefaultAsync(a => a.Id == id) ?? throw new NotFoundException("Appointment not found");

            mapper.Map(dto, appointment);

            foreach (var dtoPres in dto.PrescriptionDetails)
            {
                if (dtoPres.Id != 0)
                {
                    var existing = appointment.PrescriptionDetails.FirstOrDefault(p => p.Id == dtoPres.Id);
                    if (existing != null)
                    {
                        mapper.Map(dtoPres, existing);
                        existing.StartDate = existing.StartDate.ToUniversalTime();
                        existing.EndDate = existing.EndDate.ToUniversalTime();
                    }
                }
                else
                {
                    var newPrescription = mapper.Map<PrescriptionDetail>(dtoPres);
                    newPrescription.StartDate = newPrescription.StartDate.ToUniversalTime();
                    newPrescription.EndDate = newPrescription.EndDate.ToUniversalTime();
                    newPrescription.AppointmentId = appointment.Id;
                    appointment.PrescriptionDetails.Add(newPrescription);
                }
            }

            var dtoIds = dto.PrescriptionDetails.Select(d => d.Id).ToHashSet();
            var toRemove = appointment.PrescriptionDetails.Where(p => p.Id != 0 && !dtoIds.Contains(p.Id)).ToList();
            foreach (var remove in toRemove)
            {
                context.PrescriptionDetails.Remove(remove);
            }

            appointment.Date = appointment.Date.ToUniversalTime();

            await context.SaveChangesAsync();
            return mapper.Map<AppointmentDto>(appointment);

        }
    }
}