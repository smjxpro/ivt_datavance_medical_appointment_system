using MapsterMapper;
using MedicalAppointmentSystem.Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MedicalAppointmentSystem.Backend.Features.Doctors;

public static partial class GetDoctorList
{
    public class Handler(DatabaseContext context, IMapper mapper)
    {
        public async Task<List<DoctorDto>> HandleAsync()
        {
            var doctors = await context.Doctors.ToListAsync();

            return mapper.Map<List<DoctorDto>>(doctors);
        }
    }
}