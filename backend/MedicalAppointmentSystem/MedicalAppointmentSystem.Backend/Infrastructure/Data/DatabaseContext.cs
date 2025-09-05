using MedicalAppointmentSystem.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MedicalAppointmentSystem.Backend.Infrastructure.Data;

public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    DbSet<Appointment> Appointments { get; set; }
    DbSet<Doctor> Doctors { get; set; }
    DbSet<Patient> Patients { get; set; }
    DbSet<Medicine> Medicines { get; set; }
    DbSet<PrescriptionDetail> PrescriptionDetails { get; set; }
}