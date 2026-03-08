using Domain.Aggregates.Sessions;
using Infrastructure.Persistence.EFC.Entities;

namespace Infrastructure.Persistence.EFC.Factories;

public static class SessionEntityFactory
{
    public static SessionEntity Create() => new();

    public static SessionEntity Create(Session model)
    {
        var entity = new SessionEntity()
        {
            Id = model.Id,
            SessionOwnerId = model.SessionOwnerId,
            Date = model.Date,
            Time = model.Time,
            Location = model.Location,
            CourtDescription = model.CourtDescription,
            PlayerLevel = model.PlayerLevel,
            TotalPrice = model.TotalPrice,
            MinPlayers = model.MinPlayers,
            MaxPlayers = model.MaxPlayers,
            SportType = model.SportType,
            Notes = model.Notes,
            CreatedAt = model.CreatedAt
        };

        return entity;
    }

}
