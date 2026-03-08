namespace Presentation.Api.Models;

public sealed record CreateSessionRequest
(
    string SessionOwnerId,
    DateOnly Date,
    TimeOnly Time,
    string Location,
    string CourtDescription,
    string PlayerLevel,
    decimal TotalPrice,
    int MinPlayers,
    int MaxPlayers,
    string SportType,
    string? Notes
);
