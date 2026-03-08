using Domain.Abstractions.Repositories.Bookings;
using Domain.Aggregates.Bookings;
using Infrastructure.Persistence.EFC.Contexts;
using Infrastructure.Persistence.EFC.Entities;
using Infrastructure.Persistence.EFC.Factories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EFC.Repositories.Bookings;

public sealed class BookingRepository(DataContext context) : RepositoryBase<Booking, string, BookingEntity, DataContext>(context), IBookingRepository
{
    public async Task<int> CountBySessionIdAsync(string sessionId, CancellationToken ct = default)
        => await Set.CountAsync(x => x.SessionId == sessionId, ct);
   

    public async Task<Booking?> GetBySessionAndPlayerAsync(string sessionId, string playerId, CancellationToken ct = default)
    {
        var entity = await Set.FirstOrDefaultAsync(
          x => x.SessionId == sessionId && x.PlayerId == playerId,
          ct);

        return entity is null ? null : ToModel(entity);
    }

    protected override BookingEntity ToEntity(Booking model)          
        => BookingEntityFactory.Create(model);


    protected override Booking ToModel(BookingEntity entity)
        => Booking.Create(entity.Id, entity.SessionId, entity.PlayerId);
}
