using System.Globalization;
using KycAggregation.Api.Models;
using KycAggregation.Api.Models.CustomerData;

namespace KycAggregation.Api.Services;

public static class KycAggregationMapper
{
    public static AggregatedKycData Map(
        string ssn,
        PersonalDetails personal,
        ContactDetails contact,
        KycForm kycForm)
    {
        return new AggregatedKycData
        {
            Ssn = ssn,
            FirstName = Clean(personal.FirstName) ?? "",
            LastName = Clean(personal.SurName) ?? "",
            Address = Clean(personal.Address) ?? "",
            PhoneNumber = SelectPreferredValue(contact.PhoneNumbers, phone => phone.Preferred, phone => phone.Number),
            Email = SelectPreferredValue(contact.Emails, email => email.Preferred, email => email.EmailAddress),
            TaxCountry = FindValue(kycForm.Items, "tax_country"),
            Income = ParseIncome(FindValue(kycForm.Items, "annual_income"))
        };
    }

    // Preferred contact wins. If none is marked preferred, the first entry is used.
    public static string? SelectPreferredValue<T>(
        IEnumerable<T>? items,
        Func<T, bool> isPreferred,
        Func<T, string?> value)
    {
        if (items is null)
        {
            return null;
        }

        var list = items.ToList();
        if (list.Count == 0)
        {
            return null;
        }

        var chosen = list.FirstOrDefault(isPreferred) ?? list[0];
        return Clean(value(chosen));
    }

    public static string? FindValue(IEnumerable<KycItem>? items, string key)
    {
        var match = items?.FirstOrDefault(item => item.Key == key);
        return Clean(match?.Value);
    }

    public static int? ParseIncome(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var income)
            ? income
            : null;
    }

    private static string? Clean(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }
}
