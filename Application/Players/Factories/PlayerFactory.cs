

using Application.Players.Dto;

namespace Application.Players.Factories;

//Skapar RegisterPlayer DTO.
public static class PlayerFactory
{
    public static RegisterPlayer Create(string firstName, string lastName, string email, string? PhoneNumber)
        => new(firstName, lastName, email, PhoneNumber);
}
