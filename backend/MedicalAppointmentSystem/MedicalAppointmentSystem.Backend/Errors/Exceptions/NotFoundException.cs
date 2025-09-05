namespace MedicalAppointmentSystem.Backend.Errors.Exceptions;

public class NotFoundException(string message, string error = "Not Found") : Exception(message)
{
    public string Error { get; } = error;
}
