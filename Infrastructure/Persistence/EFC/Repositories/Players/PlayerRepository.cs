using Domain.Abstractions.Repositories.Players;
using Domain.Aggregates.Players;
using Infrastructure.Persistence.EFC.Contexts;
using Infrastructure.Persistence.EFC.Entities;
using Infrastructure.Persistence.EFC.Factories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EFC.Repositories.Players;

//Konkret implementation av Repository Pattern.Mappar mellan entity och domänmodell.
public sealed class PlayerRepository(DataContext context) : RepositoryBase<Player, string, PlayerEntity, DataContext>(context), IPlayerRepository
{
    public async Task<Player?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var entity = await Set.FirstOrDefaultAsync(x => x.Email == email, ct);
        return entity is null ? null : ToModel(entity);
    }

    protected override PlayerEntity ToEntity(Player model)
        => PlayerEntityFactory.Create(model);


    protected override Player ToModel(PlayerEntity entity)
        => Player.Create(entity.Id, entity.FirstName, entity.LastName, entity.Email, entity.PhoneNumber);
}
