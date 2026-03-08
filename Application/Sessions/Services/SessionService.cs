using Application.Common.Results;
using Application.Sessions.Abstractions;
using Application.Sessions.Dto;
using Domain.Abstractions.Repositories.Sessions;
using Domain.Aggregates.Sessions;

namespace Application.Sessions.Services;

public sealed class SessionService(ISessionRepository repo) : ISessionService
{
    public async Task<Result<Session?>> CreateSessionAsync(CreateSession dto, CancellationToken ct = default)
    {
        if (dto is null)
            throw new ArgumentNullException("CreateSession is required");

        if (dto.MinPlayers > dto.MaxPlayers)
            throw new ArgumentException("Min players cannot exceed max players");
        if (dto.Date < DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException("Date cannot be in the past");

        var session = Session.Create
            (
                Guid.NewGuid().ToString(),
                dto.SessionOwnerId,
                dto.Date,
                dto.Time,
                dto.Location,
                dto.CourtDescription,
                dto.PlayerLevel,
                dto.TotalPrice,
                dto.MinPlayers,
                dto.MaxPlayers,
                dto.SportType,
                dto.Notes
            );
        var created = await repo.CreateAsync(session, ct);
        return created is null
             ? Result<Session?>.Failure(new Error("400", "Something went wrong!"))
            : Result<Session?>.Success(created);
    }
    public async Task<Result<Session?>> GetSessionByIdAsync(string id, CancellationToken ct = default)
     {
        var session = await repo.GetByIdAsync(id, ct);
        return session is null
            ? Result<Session?>.Failure(new Error("404", "Session not found"))
            : Result<Session?>.Success(session);
     }

    public async Task<Result<IReadOnlyList<Session>>> GetSessionsAsync(CancellationToken ct = default)
    {
        var sessions = await repo.GetAllAsync(ct);
        return Result<IReadOnlyList<Session>>.Success(sessions);
    }
}
