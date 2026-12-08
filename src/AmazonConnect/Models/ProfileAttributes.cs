using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ProfileAttributes
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountNumber")]
    public ProfileDimension? AccountNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalInformation")]
    public ExtraLengthValueProfileDimension? AdditionalInformation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public ProfileDimension? FirstName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public ProfileDimension? LastName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MiddleName")]
    public ProfileDimension? MiddleName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GenderString")]
    public ProfileDimension? GenderString { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartyTypeString")]
    public ProfileDimension? PartyTypeString { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthDate")]
    public DateDimension? BirthDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumber")]
    public ProfileDimension? PhoneNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BusinessName")]
    public ProfileDimension? BusinessName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BusinessPhoneNumber")]
    public ProfileDimension? BusinessPhoneNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomePhoneNumber")]
    public ProfileDimension? HomePhoneNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MobilePhoneNumber")]
    public ProfileDimension? MobilePhoneNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailAddress")]
    public ProfileDimension? EmailAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersonalEmailAddress")]
    public ProfileDimension? PersonalEmailAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BusinessEmailAddress")]
    public ProfileDimension? BusinessEmailAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public AddressDimension? Address { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShippingAddress")]
    public AddressDimension? ShippingAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MailingAddress")]
    public AddressDimension? MailingAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingAddress")]
    public AddressDimension? BillingAddress { get; init; }

    /// <summary>
    /// A field to describe values to segment on within attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public IReadOnlyDictionary<string, AttributeDimension>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileType")]
    public ProfileTypeDimension? ProfileType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProfileAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountNumber.ValueEquals(other.AccountNumber)
            && AdditionalInformation.ValueEquals(other.AdditionalInformation)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && MiddleName.ValueEquals(other.MiddleName)
            && GenderString.ValueEquals(other.GenderString)
            && PartyTypeString.ValueEquals(other.PartyTypeString)
            && BirthDate.ValueEquals(other.BirthDate)
            && PhoneNumber.ValueEquals(other.PhoneNumber)
            && BusinessName.ValueEquals(other.BusinessName)
            && BusinessPhoneNumber.ValueEquals(other.BusinessPhoneNumber)
            && HomePhoneNumber.ValueEquals(other.HomePhoneNumber)
            && MobilePhoneNumber.ValueEquals(other.MobilePhoneNumber)
            && EmailAddress.ValueEquals(other.EmailAddress)
            && PersonalEmailAddress.ValueEquals(other.PersonalEmailAddress)
            && BusinessEmailAddress.ValueEquals(other.BusinessEmailAddress)
            && Address.ValueEquals(other.Address)
            && ShippingAddress.ValueEquals(other.ShippingAddress)
            && MailingAddress.ValueEquals(other.MailingAddress)
            && BillingAddress.ValueEquals(other.BillingAddress)
            && Attributes.ValueEquals(other.Attributes)
            && ProfileType.ValueEquals(other.ProfileType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountNumber);
        hash.AddValue(AdditionalInformation);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(MiddleName);
        hash.AddValue(GenderString);
        hash.AddValue(PartyTypeString);
        hash.AddValue(BirthDate);
        hash.AddValue(PhoneNumber);
        hash.AddValue(BusinessName);
        hash.AddValue(BusinessPhoneNumber);
        hash.AddValue(HomePhoneNumber);
        hash.AddValue(MobilePhoneNumber);
        hash.AddValue(EmailAddress);
        hash.AddValue(PersonalEmailAddress);
        hash.AddValue(BusinessEmailAddress);
        hash.AddValue(Address);
        hash.AddValue(ShippingAddress);
        hash.AddValue(MailingAddress);
        hash.AddValue(BillingAddress);
        hash.AddValue(Attributes);
        hash.AddValue(ProfileType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
