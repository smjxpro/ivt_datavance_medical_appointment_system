using MedicalAppointmentSystem.Backend.Features.Medicines;

namespace MedicalAppointmentSystem.Backend.Features.Appointments;

public record PrescriptionDetailDto
{
    public int Id { get; set; }
    public MedicineDto Medicine { get; set; }
    public int Quantity { get; set; }
}