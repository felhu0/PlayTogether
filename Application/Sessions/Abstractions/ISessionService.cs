using Application.Common.Results;
using Application.Sessions.Dto;
using Domain.Aggregates.Sessions;

namespace Application.Sessions.Abstractions;

public interface ISessionService
{
    Task<Result<Session?>> CreateSessionAsync(CreateSession dto, CancellationToken ct = default);
    Task<Result<Session?>> GetSessionByIdAsync(string id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Session>>> GetSessionsAsync(CancellationToken ct = default);
}
