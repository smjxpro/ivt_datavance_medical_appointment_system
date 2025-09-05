namespace MedicalAppointmentSystem.Backend.Errors.Exceptions;

public class BadRequestException(string message, string error = "Bad Request") : Exception(message)
{
    public string Error { get; } = error;
}
