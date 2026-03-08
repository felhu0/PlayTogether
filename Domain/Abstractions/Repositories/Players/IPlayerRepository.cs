using Domain.Aggregates.Players;

namespace Domain.Abstractions.Repositories.Players;

public interface IPlayerRepository : IRepositoryBase<Player, string>
{
    Task<Player?> GetByEmailAsync(string email, CancellationToken ct = default);
}

