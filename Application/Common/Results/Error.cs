namespace Application.Common.Results;

public sealed record Error(string code, string Message)
{
    public static readonly Error None = new("none", "");
}

