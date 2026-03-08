namespace Application.Players.Dto;

//DTO isolerar domänmodellen från externa lager och gör systemet mer förändringsbart.
public sealed record RegisterPlayer
(
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber
);

