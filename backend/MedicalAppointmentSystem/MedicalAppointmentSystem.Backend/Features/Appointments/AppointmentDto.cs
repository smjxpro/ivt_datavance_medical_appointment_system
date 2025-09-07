using MedicalAppointmentSystem.Backend.Domain.Entities;
using MedicalAppointmentSystem.Backend.Features.Doctors;
using MedicalAppointmentSystem.Backend.Features.Patients;

namespace MedicalAppointmentSystem.Backend.Features.Appointments;

public record AppointmentDto(int Id,
    int PatientId,
    PatientDto? Patient,
    int DoctorId,
    DoctorDto? Doctor,
    DateTimeOffset Date,
    VisitType VisitType,
    string Diagnosis,
    string Notes,
    List<PrescriptionDetailDto> PrescriptionDetails);