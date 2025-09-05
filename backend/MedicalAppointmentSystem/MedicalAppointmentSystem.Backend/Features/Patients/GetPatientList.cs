using MapsterMapper;
using MedicalAppointmentSystem.Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MedicalAppointmentSystem.Backend.Features.Patients;

public static partial class GetPatientList
{

    public class Handler(DatabaseContext context, IMapper mapper)
    {
        public async Task<List<PatientDto>> HandleAsync()
        {
            var patients = await context.Patients.ToListAsync();

            return mapper.Map<List<PatientDto>>(patients);
        }
    }
}