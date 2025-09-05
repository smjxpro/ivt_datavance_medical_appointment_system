using MedicalAppointmentSystem.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MedicalAppointmentSystem.Backend.Infrastructure.Data;

public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Medicine> Medicines { get; set; }
    public DbSet<PrescriptionDetail> PrescriptionDetails { get; set; }
}