using Domain.Aggregates.Bookings;

namespace Domain.Abstractions.Repositories.Bookings;

public interface IBookingRepository : IRepositoryBase<Booking, string>
{
    Task<Booking?> GetBySessionAndPlayerAsync(string sessionId, string playerId, CancellationToken ct = default);
    Task<int> CountBySessionIdAsync(string sessionId, CancellationToken ct = default);
}
