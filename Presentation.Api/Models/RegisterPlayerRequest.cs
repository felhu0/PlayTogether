namespace Presentation.Api.Models;

public sealed record RegisterPlayerRequest
(
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber
);
