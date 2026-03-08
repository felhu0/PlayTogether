namespace Infrastructure.Persistence.EFC.Entities;

public sealed class SessionEntity
{
    public string Id { get; set; } = default!;

    public string SessionOwnerId { get; set; } = default!;

    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }

    public string Location { get; set; } = default!;
    public string CourtDescription { get; set; } = default!;

    public string PlayerLevel { get; set; } = default!;

    public decimal TotalPrice { get; set; }

    public int MinPlayers { get; set; }
    public int MaxPlayers { get; set; }

    public string SportType { get; set; } = default!;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
}
