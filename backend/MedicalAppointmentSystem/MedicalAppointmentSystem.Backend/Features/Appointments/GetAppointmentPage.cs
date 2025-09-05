using MapsterMapper;
using MedicalAppointmentSystem.Backend.Domain.Types;
using MedicalAppointmentSystem.Backend.Extensions;
using MedicalAppointmentSystem.Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MedicalAppointmentSystem.Backend.Features.Appointments;

public static class GetAppointmentPage
{
    public record GetAppointmentPageRequestDto(int? PageNumber, int? PageSize, string? Keyword)
    {
        public int Page => PageNumber ?? 1;
        public int Size => PageSize ?? 10;
    };

    public class Handler(DatabaseContext context, IMapper mapper)
    {
        public async Task<PagedList<AppointmentDto>> HandleAsync(GetAppointmentPageRequestDto dto)
        {
            var appointmentPage = await context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .Include(a => a.PrescriptionDetails)
                .Where(a => string.IsNullOrEmpty(dto.Keyword) || EF.Functions.ILike(a.Doctor.Name, $"%{dto.Keyword}%") || EF.Functions.ILike(a.Patient.Name, $"%{dto.Keyword}%"))
                .ToPagedListAsync(dto.Page, dto.Size);

            return mapper.Map<PagedList<AppointmentDto>>(appointmentPage);
        }
    }
}