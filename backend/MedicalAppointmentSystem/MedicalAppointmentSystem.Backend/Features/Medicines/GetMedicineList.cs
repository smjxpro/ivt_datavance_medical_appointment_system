using MapsterMapper;
using MedicalAppointmentSystem.Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MedicalAppointmentSystem.Backend.Features.Medicines;

public static class GetMedicineList
{
    public class Handler(DatabaseContext context, IMapper mapper)
    {
        public async Task<List<MedicineDto>> HandleAsync()
        {
            var medicines = await context.Medicines.ToListAsync();

            return mapper.Map<List<MedicineDto>>(medicines);
        }
    }
}