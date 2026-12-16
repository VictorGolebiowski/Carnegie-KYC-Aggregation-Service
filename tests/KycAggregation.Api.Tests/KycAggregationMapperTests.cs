using KycAggregation.Api.Models;
using KycAggregation.Api.Models.CustomerData;
using KycAggregation.Api.Services;

namespace KycAggregation.Api.Tests;

public class KycAggregationMapperTests
{
    [Fact]
    public void Map_uses_tax_country_when_the_kyc_item_is_present()
    {
        var result = Map(new KycItem { Key = "tax_country", Value = "SE" });

        Assert.Equal("SE", result.TaxCountry);
    }

    [Fact]
    public void Map_returns_null_tax_country_when_the_kyc_item_is_missing()
    {
        var result = Map();

        Assert.Null(result.TaxCountry);
    }

    [Fact]
    public void Map_selects_the_preferred_phone_and_email()
    {
        var result = Map(
            phones:
            [
                new PhoneNumber { Preferred = false, Number = "111" },
                new PhoneNumber { Preferred = true, Number = "070-123 45 67" }
            ],
            emails:
            [
                new Email { Preferred = false, EmailAddress = "other@example.com" },
                new Email { Preferred = true, EmailAddress = "erik@example.se" }
            ]);

        Assert.Equal("070-123 45 67", result.PhoneNumber);
        Assert.Equal("erik@example.se", result.Email);
    }

    [Fact]
    public void Map_uses_the_first_phone_and_email_when_none_is_preferred()
    {
        var result = Map(
            phones:
            [
                new PhoneNumber { Preferred = false, Number = "070-111 11 11" },
                new PhoneNumber { Preferred = false, Number = "070-222 22 22" }
            ],
            emails:
            [
                new Email { Preferred = false, EmailAddress = "first@example.se" },
                new Email { Preferred = false, EmailAddress = "second@example.se" }
            ]);

        Assert.Equal("070-111 11 11", result.PhoneNumber);
        Assert.Equal("first@example.se", result.Email);
    }

    [Fact]
    public void Map_returns_null_phone_and_email_when_contact_lists_are_empty()
    {
        var result = Map();

        Assert.Null(result.PhoneNumber);
        Assert.Null(result.Email);
    }

    [Fact]
    public void Map_parses_annual_income_to_an_integer()
    {
        var result = Map(new KycItem { Key = "annual_income", Value = "550000" });

        Assert.Equal(550000, result.Income);
    }

    [Fact]
    public void Map_returns_null_income_when_annual_income_is_missing()
    {
        var result = Map();

        Assert.Null(result.Income);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-a-number")]
    [InlineData("550000.50")]
    public void ParseIncome_returns_null_when_the_value_is_not_an_integer(string? raw)
    {
        Assert.Null(KycAggregationMapper.ParseIncome(raw));
    }

    private static AggregatedKycData Map(
        params KycItem[] items)
    {
        return Map(phones: null, emails: null, items);
    }

    private static AggregatedKycData Map(
        IEnumerable<PhoneNumber>? phones,
        IEnumerable<Email>? emails,
        params KycItem[] items)
    {
        return KycAggregationMapper.Map(
            "19800115-1234",
            new PersonalDetails
            {
                FirstName = "Erik",
                SurName = "Johansson",
                Address = "Storgatan 1, 111 22 Stockholm"
            },
            new ContactDetails
            {
                PhoneNumbers = phones?.ToList() ?? [],
                Emails = emails?.ToList() ?? []
            },
            new KycForm
            {
                Items = items.ToList()
            });
    }
}
