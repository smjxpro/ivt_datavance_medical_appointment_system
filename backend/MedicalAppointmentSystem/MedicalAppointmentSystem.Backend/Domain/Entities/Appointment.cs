namespace MedicalAppointmentSystem.Backend.Domain.Entities;

public class Appointment
{
    public int Id { get; set; }
    public DateTimeOffset Date { get; set; }

    public VistType VisitType { get; set; }

    public string Diagnosis { get; set; }

    public string Notes { get; set; }
    public Guid PatientId { get; set; }
    public Patient Patient { get; set; }
    public Guid DoctorId { get; set; }
    public Doctor Doctor { get; set; }

    public ICollection<PrescriptionDetail> PrescriptionDetails { get; set; } = [];

}

public enum VistType
{
    First,
    FollowUp
}