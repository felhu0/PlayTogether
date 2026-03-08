using Domain.Aggregates.Bookings;
using Infrastructure.Persistence.EFC.Entities;

namespace Infrastructure.Persistence.EFC.Factories;

public static class BookingEntityFactory
{
    public static BookingEntity Create(Booking model)
     => new()
     {
         Id = model.Id,
         SessionId = model.SessionId,
         PlayerId = model.PlayerId,
         CreatedAt = model.CreatedAt
     };
}
