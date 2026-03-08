namespace Domain.Aggregates.Players;

//Player är en Aggregate Root som inkapslar affärsregler och säkerställer att objektet alltid är i ett giltigt tillstånd, utan beroenden till infrastruktur.
public sealed class Player
{
    private static string Required(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{nameof(value)} is required");

        return value.Trim();
    }

    private static string NormalizeEmail(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{nameof(value)} is required");

        var normalized = value.Trim();

        if (string.IsNullOrWhiteSpace(normalized))
            throw new ArgumentException($"{nameof(normalized)} is required");
        return normalized;
    }

    private Player(string id, string firstName, string lastName, string email, string? phoneNumber)
    {
        Id = Required(id);
        FirstName = Required(firstName);
        LastName = Required(lastName);
        Email = NormalizeEmail(email);

        if(!string.IsNullOrWhiteSpace(phoneNumber))
            PhoneNumber = Required(phoneNumber);

    }

    public string Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string? PhoneNumber { get; private set; }

    public static Player Create(string id, string firstName, string lastName, string email, string? phoneNumber)
        => new(id, firstName, lastName, email, phoneNumber);
}


