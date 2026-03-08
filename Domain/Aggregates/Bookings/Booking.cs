namespace Domain.Aggregates.Bookings;

public sealed class Booking
{
    private static string Required(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} is required");

        return value.Trim();
    }

    private Booking(string id, string sessionId, string playerId)
    {
        Id = Required(id, nameof(id));
        SessionId = Required(sessionId, nameof(sessionId));
        PlayerId = Required(playerId, nameof(playerId));
        CreatedAt = DateTime.UtcNow;
    }

    public string Id { get; private set; }
    public string SessionId { get; private set; }
    public string PlayerId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static Booking Create(string id, string sessionId, string playerId)
        => new(id, sessionId, playerId);
}
