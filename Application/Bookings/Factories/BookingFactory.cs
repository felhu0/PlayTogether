using Application.Bookings.Dto;

namespace Application.Bookings.Factories;

public static class BookingFactory
{
    public static CreateBooking Create(string sessionId, string playerId)
        => new(sessionId, playerId);
}
