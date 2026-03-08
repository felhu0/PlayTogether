using Application.Sessions.Dto;

namespace Application.Sessions.Factories;

public static class SessionFactory
{
    public static CreateSession Create(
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
        => new(
            sessionOwnerId,
            date,
            time,
            location,
            courtDescription,
            playerLevel,
            totalPrice,
            minPlayers,
            maxPlayers,
            sportType,
            notes
        );
}
