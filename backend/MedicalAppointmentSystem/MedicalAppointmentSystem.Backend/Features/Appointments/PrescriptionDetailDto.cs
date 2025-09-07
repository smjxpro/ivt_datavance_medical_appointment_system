using MedicalAppointmentSystem.Backend.Features.Medicines;

namespace MedicalAppointmentSystem.Backend.Features.Appointments;

public record PrescriptionDetailDto
{
    public int Id { get; set; }

    public int MedicineId { get; set; }
    public MedicineDto? Medicine { get; set; }
    public int Quantity { get; set; }
    public string Dosage { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string Notes { get; set; }

    public int AppointmentId { get; set; }
}