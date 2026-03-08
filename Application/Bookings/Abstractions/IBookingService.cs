using Application.Bookings.Dto;
using Application.Common.Results;
using Domain.Aggregates.Bookings;

namespace Application.Bookings.Abstractions;

public interface IBookingService
{
    Task<Result<Booking?>> CreateBookingAsync(CreateBooking dto, CancellationToken ct = default);
}
