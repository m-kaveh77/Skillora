
using Skillora.Domain.Common;
using Skillora.Domain.Exceptions;

namespace Skillora.Domain.ValueObjects;

public sealed class Email : ValueObject
{
    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BusinessRuleException(
                "Email cannot be empty."
            );
        }

        var normalizedValue = value.Trim().ToLowerInvariant();

        if (normalizedValue.Length > 254)
        {
            throw new BusinessRuleException(
                "Email cannot exceed 254 characters."
            );
        }

        var parts = normalizedValue.Split('@');

        if (parts.Length != 2)
        {
            throw new BusinessRuleException(
                "Email format is invalid."
            );
        }

        var localPart = parts[0];
        var domainPart = parts[1];

        if (string.IsNullOrWhiteSpace(localPart) ||
            string.IsNullOrWhiteSpace(domainPart))
        {
            throw new BusinessRuleException(
                "Email format is invalid."
            );
        }

        if (localPart.Length > 64 ||
            domainPart.Length > 253)
        {
            throw new BusinessRuleException(
                "Email format is invalid."
            );
        }

        if (localPart.StartsWith('.') ||
            localPart.EndsWith('.') ||
            localPart.Contains(".."))
        {
            throw new BusinessRuleException(
                "Email format is invalid."
            );
        }

        if (!System.Net.Mail.MailAddress.TryCreate(
                normalizedValue,
                out var address) ||
            !string.Equals(
                address.Address,
                normalizedValue,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessRuleException(
                "Email format is invalid."
            );
        }

        return new Email(normalizedValue);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }
}
