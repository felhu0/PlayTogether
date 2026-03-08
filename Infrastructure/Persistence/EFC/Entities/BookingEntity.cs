namespace Infrastructure.Persistence.EFC.Entities;

public sealed class BookingEntity
{
    public string Id { get; set; } = default!;
    public string SessionId { get; set; } = default!;
    public string PlayerId { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}
