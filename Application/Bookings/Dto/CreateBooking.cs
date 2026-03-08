namespace Application.Bookings.Dto;

public sealed record CreateBooking
(
    string SessionId,
    string PlayerId
);
