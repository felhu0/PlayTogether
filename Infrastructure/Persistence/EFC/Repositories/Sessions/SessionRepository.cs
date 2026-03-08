using Domain.Abstractions.Repositories.Sessions;
using Domain.Aggregates.Sessions;
using Infrastructure.Persistence.EFC.Contexts;
using Infrastructure.Persistence.EFC.Entities;
using Infrastructure.Persistence.EFC.Factories;

namespace Infrastructure.Persistence.EFC.Repositories.Sessions;

public sealed class SessionRepository(DataContext context) : RepositoryBase<Session, string, SessionEntity, DataContext>(context), ISessionRepository
{
    protected override SessionEntity ToEntity(Session model)
        => SessionEntityFactory.Create(model);


    protected override Session ToModel(SessionEntity entity)
        => Session.Create(
                entity.Id,
                entity.SessionOwnerId,
                entity.Date,
                entity.Time,
                entity.Location,
                entity.CourtDescription,
                entity.PlayerLevel,
                entity.TotalPrice,
                entity.MinPlayers,
                entity.MaxPlayers,
                entity.SportType,
                entity.Notes
            );
}
