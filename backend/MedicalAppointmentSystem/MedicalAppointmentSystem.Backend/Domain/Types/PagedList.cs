namespace MedicalAppointmentSystem.Backend.Domain.Types;

public record PagedList<T>
{
    public int Page { get; init; }
    public int Size { get; init; }
    public long TotalItems { get; init; }
    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)Size);
    public ICollection<T> Items { get; init; } = [];

}