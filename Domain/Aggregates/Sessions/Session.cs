namespace Domain.Aggregates.Sessions;

public sealed class Session
{
    private static string Required(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} is required");

        return value.Trim();
    }

    private static int RequiredPositive(int value, string fieldName)
    {
        if (value <= 0)
            throw new ArgumentException($"{fieldName} must be greater than 0");

        return value;
    }

    private static decimal RequiredNonNegative(decimal value, string fieldName)
    {
        if (value < 0)
            throw new ArgumentException($"{fieldName} cannot be negative");

        return value;
    }

    private Session(
        string id,
        string sessionOwnerId,
        DateOnly date,
        TimeOnly time,
        string location,
        string courtDescription,
        string playerLevel,
        decimal totalPrice,
        int minPlayers,
        int maxPlayers,
        string sportType,
        string? notes)
    {
        Id = Required(id, nameof(id));
        SessionOwnerId = Required(sessionOwnerId, nameof(sessionOwnerId));

        Date = date;
        Time = time;

        Location = Required(location, nameof(location));
        CourtDescription = Required(courtDescription, nameof(courtDescription));
        PlayerLevel = Required(playerLevel, nameof(playerLevel));
        SportType = Required(sportType, nameof(sportType));

        TotalPrice = RequiredNonNegative(totalPrice, nameof(totalPrice));

        MinPlayers = RequiredPositive(minPlayers, nameof(minPlayers));
        MaxPlayers = RequiredPositive(maxPlayers, nameof(maxPlayers));

        if (MinPlayers > MaxPlayers)
            throw new ArgumentException("MinPlayers cannot exceed MaxPlayers");

        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();

        CreatedAt = DateTime.UtcNow;
    }

    public string Id { get; private set; }
    public string SessionOwnerId { get; private set; }

    public DateOnly Date { get; private set; }
    public TimeOnly Time { get; private set; }

    public string Location { get; private set; }
    public string CourtDescription { get; private set; }
    public string PlayerLevel { get; private set; }

    public decimal TotalPrice { get; private set; }

    public int MinPlayers { get; private set; }
    public int MaxPlayers { get; private set; }

    public string SportType { get; private set; }
    public string? Notes { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public static Session Create(
        string id,
        string sessionOwnerId,
        DateOnly date,
        TimeOnly time,
        string location,
        string courtDescription,
        string playerLevel,
        decimal totalPrice,
        int minPlayers,
        int maxPlayers,
        string sportType,
        string? notes)
        => new(id, sessionOwnerId, date, time, location, courtDescription, playerLevel, totalPrice, minPlayers, maxPlayers, sportType, notes);
}
