using Application.Extensions;
using Infrastructure.Extensions;
using Application.Players.Abstractions;
using Application.Players.Factories;
using Infrastructure.Persistence.EFC.Contexts;
using Application.Sessions.Abstractions;
using Application.Sessions.Factories;
using Presentation.Api.Models;
using Application.Bookings.Abstractions;
using Application.Bookings.Factories;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddApplication(builder.Configuration, builder.Environment);
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<DataContext>();
    await context.Database.EnsureCreatedAsync();
}
app.MapOpenApi();
app.UseHttpsRedirection();

app.MapPost("/api/players", async (RegisterPlayerRequest req, IPlayerService service, CancellationToken ct = default) =>
{
    var dto = PlayerFactory.Create(req.FirstName, req.LastName, req.Email, req.PhoneNumber);

    var result = await service.RegisterPlayerAsync(dto, ct);

    return result.IsSuccess
        ? Results.Created("/api/players/{result.Value.Id}", result.Value)
        : Results.Problem(result.Error.Message);
});

app.MapPost("/api/sessions", async (CreateSessionRequest req, ISessionService service, CancellationToken ct = default) =>
{
    var dto = SessionFactory.Create(
        req.SessionOwnerId,
        req.Date,
        req.Time,
        req.Location,
        req.CourtDescription,
        req.PlayerLevel,
        req.TotalPrice,
        req.MinPlayers,
        req.MaxPlayers,
        req.SportType,
        req.Notes
        );
    var result = await service.CreateSessionAsync( dto, ct);
    return result.IsSuccess
        ? Results.Created("/api/sessions/{result.Value.Id}", result.Value)
        : Results.Problem(result.Error.Message);
});

app.MapPost("/api/sessions/{sessionId}/bookings", async (string sessionId, CreateBookingRequest req, IBookingService service, CancellationToken ct = default) =>
{
    var dto = BookingFactory.Create(
        sessionId,
        req.PlayerId
    );
    var result = await service.CreateBookingAsync( dto, ct);

    return result.IsSuccess
        ? Results.Created($"/api/bookings/{result.Value!.Id}", result.Value)
        : Results.Problem(result.Error.Message);
});

app.Run();

