namespace MedicalAppointmentSystem.Backend.Domain.Entities;

public class PrescriptionDetail
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public int MedicineId { get; set; }
    public Medicine Medicine { get; set; }
    public string Dosage { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string Notes { get; set; }
}