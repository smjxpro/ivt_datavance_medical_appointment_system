using MapsterMapper;
using MedicalAppointmentSystem.Backend.Domain.Entities;
using MedicalAppointmentSystem.Backend.Domain.Types;
using MedicalAppointmentSystem.Backend.Extensions;
using MedicalAppointmentSystem.Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MedicalAppointmentSystem.Backend.Features.Appointments;

public static class GetAppointmentPage
{
    public record GetAppointmentPageRequestDto
    {
        public int? PageNumber { get; init; } = 1;
        public int? PageSize { get; init; } = 10;
        public string? Keyword { get; init; }

        public int? DoctorId { get; init; }
        public VisitType? VisitType { get; init; }
    };

    public class Handler(DatabaseContext context, IMapper mapper)
    {
        public async Task<PagedList<AppointmentDto>> HandleAsync(GetAppointmentPageRequestDto dto)
        {
            var appointmentPage = await context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .Include(a => a.PrescriptionDetails)
                .Where(a => dto.DoctorId == null || a.DoctorId == dto.DoctorId)
                .Where(a => dto.VisitType == null || a.VisitType == dto.VisitType)
                .Where(a => string.IsNullOrEmpty(dto.Keyword) || EF.Functions.ILike(a.Doctor.Name, $"%{dto.Keyword}%") || EF.Functions.ILike(a.Patient.Name, $"%{dto.Keyword}%"))
                .ToPagedListAsync(dto.PageNumber, dto.PageSize);

            return mapper.Map<PagedList<AppointmentDto>>(appointmentPage);
        }
    }
}