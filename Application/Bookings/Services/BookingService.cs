using Application.Bookings.Abstractions;
using Application.Bookings.Dto;
using Application.Common.Results;
using Domain.Abstractions.Repositories.Bookings;
using Domain.Abstractions.Repositories.Sessions;
using Domain.Aggregates.Bookings;

namespace Application.Bookings.Services
{
    //BookingService hanterar användningsfallet att skapa en bokning genom att samordna validering, affärsregler och dataåtkomst.
    public sealed class BookingService(IBookingRepository bookingRepo, ISessionRepository sessionRepo) : IBookingService
    {

        public async Task<Result<Booking?>> CreateBookingAsync(CreateBooking dto, CancellationToken ct = default)
        {
            if (dto is null)
                throw new ArgumentNullException(nameof(dto), "CreateBooking is required");

            var session = await sessionRepo.GetByIdAsync(dto.SessionId, ct);
            if (session is null)
                return Result<Booking?>.Failure(new Error("404", "Session not found"));

            var existing = await bookingRepo.GetBySessionAndPlayerAsync(dto.SessionId, dto.PlayerId, ct);
            if (existing is not null)
                return Result<Booking?>.Failure(new Error("409", "Player already booked this session"));

            var bookedCount = await bookingRepo.CountBySessionIdAsync(dto.SessionId, ct);
            if (bookedCount >= session.MaxPlayers)
                return Result<Booking?>.Failure(new Error("409", "Session is full"));


            var booking = Booking.Create(Guid.NewGuid().ToString(), dto.SessionId, dto.PlayerId);

            var created = await bookingRepo.CreateAsync(booking, ct);

            return created is null
                ? Result<Booking?>.Failure(new Error("400", "Something went wrong!"))
                : Result<Booking?>.Success(created);
        }
    }
}
