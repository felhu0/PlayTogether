namespace Application.Sessions.Dto;

public sealed record CreateSession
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
