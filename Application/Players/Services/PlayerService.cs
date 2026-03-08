using Application.Common.Results;
using Application.Players.Abstractions;
using Application.Players.Dto;
using Domain.Abstractions.Repositories.Players;
using Domain.Aggregates.Players;

namespace Application.Players.Services;

public sealed class PlayerService(IPlayerRepository repo) : IPlayerService
{
     public async Task<Result<Player?>> RegisterPlayerAsync(RegisterPlayer dto, CancellationToken ct = default)
    {
        if (dto is null)
            throw new ArgumentNullException("RegisterPlayer is required");

        var existing = await repo.GetByEmailAsync(dto.Email, ct);
        if (existing is not null)
            throw new ArgumentException("Player with same email already exists");

        var player = Player.Create
            (
                Guid.NewGuid().ToString(),
                dto.FirstName,
                dto.LastName,
                dto.Email,
                dto.PhoneNumber
            );

        var created = await repo.CreateAsync(player, ct);
        return created is null
            ? Result<Player?>.Failure(new Error("400", "Something went wrong!"))
            : Result<Player?>.Success(created);
    }
    public async Task<Result<Player?>> GetPlayerByEmailAsync(string email, CancellationToken ct = default)
    {
        var player = await repo.GetByEmailAsync(email, ct);
        return player is null
            ? Result<Player?>.Failure(new Error("404", "Player not found"))
            : Result<Player?>.Success(player);
    }

    public async Task<Result<Player?>> GetPlayerByIdAsync(string id, CancellationToken ct = default)
    {
        var player = await repo.GetByIdAsync(id, ct);
        return player is null
            ? Result<Player?>.Failure(new Error("404", "Player not found"))
            : Result<Player?>.Success(player);
    }

    public async Task<Result<IReadOnlyList<Player>>> GetPlayersAsync(CancellationToken ct = default)
    {
        var players = await repo.GetAllAsync(ct);
        return Result<IReadOnlyList<Player>>.Success(players);
    }
   
}

