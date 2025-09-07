using MedicalAppointmentSystem.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MedicalAppointmentSystem.Backend.Infrastructure.Data;

public class DatabaseSeeder
{
    public static void SeedDatabase(DatabaseContext context)
    {
        // context.Database.EnsureCreated();
        // context.Database.EnsureDeleted();
        // context.Database.EnsureCreated();

        context.Database.Migrate();

        // Seed Doctors

        if (!context.Doctors.Any())
        {
            var doctors = new List<Doctor>
            {
                new() { Name = "Dr. Smith" },
                new() { Name = "Dr. Brown" },
                new() { Name = "Dr. Jones" }
            };

            context.Doctors.AddRange(doctors);
            context.SaveChanges();
        }

        // Seed Patients
        if (!context.Patients.Any())
        {
            var patients = new List<Patient>
            {
                new() { Name = "John Doe" },
                new() { Name = "Jane Doe"},
                new() { Name = "Bob Smith" }
            };

            context.Patients.AddRange(patients);
            context.SaveChanges();
        }

        // Seed Medicines

        if (!context.Medicines.Any())
        {
            var medicines = new List<Medicine>
            {
                new() { Name = "Paracetamol" },
                new() { Name = "Ibuprofen" },
                new() { Name = "Aspirin" },
                new() { Name = "Acetaminophen" },
                new() { Name = "Tylenol" }
            };

            context.Medicines.AddRange(medicines);
            context.SaveChanges();
        }
    }
}