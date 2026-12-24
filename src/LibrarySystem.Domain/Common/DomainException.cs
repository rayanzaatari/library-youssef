namespace LibrarySystem.Domain.Common;

public class DomainException(string code) : Exception(code)
{
    public string Code { get; } = code; // translated later by the Web layer
}