namespace MedicalAppointmentSystem.Backend.Domain.Entities;

public class Appointment
{
    public int Id { get; set; }
    public DateTimeOffset Date { get; set; }

    public VisitType VisitType { get; set; }

    public string Diagnosis { get; set; }

    public string Notes { get; set; }
    public int PatientId { get; set; }
    public Patient Patient { get; set; }
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; }

    public ICollection<PrescriptionDetail> PrescriptionDetails { get; set; } = [];

}

public enum VisitType
{
    First,
    FollowUp
}