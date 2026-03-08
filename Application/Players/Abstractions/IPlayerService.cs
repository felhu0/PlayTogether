

using Application.Common.Results;
using Application.Players.Dto;
using Domain.Aggregates.Players;

namespace Application.Players.Abstractions;

//Definierar kontrakt för användarrelaterad affärslogik.
public interface IPlayerService
{
    Task<Result<Player?>> RegisterPlayerAsync(RegisterPlayer dto, CancellationToken ct = default);
    Task<Result<Player?>> GetPlayerByIdAsync(string id, CancellationToken ct = default);
    Task<Result<Player?>> GetPlayerByEmailAsync(string email, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Player>>> GetPlayersAsync(CancellationToken ct = default);
}
