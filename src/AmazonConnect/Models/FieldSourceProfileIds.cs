using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record FieldSourceProfileIds
{
    /// <summary>
    /// A unique identifier for the account number field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountNumber")]
    public string? AccountNumber { get; init; }

    /// <summary>
    /// A unique identifier for the additional information field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalInformation")]
    public string? AdditionalInformation { get; init; }

    /// <summary>
    /// A unique identifier for the party type field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartyType")]
    public string? PartyType { get; init; }

    /// <summary>
    /// A unique identifier for the business name field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BusinessName")]
    public string? BusinessName { get; init; }

    /// <summary>
    /// A unique identifier for the first name field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// A unique identifier for the middle name field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MiddleName")]
    public string? MiddleName { get; init; }

    /// <summary>
    /// A unique identifier for the last name field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// A unique identifier for the birthdate field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthDate")]
    public string? BirthDate { get; init; }

    /// <summary>
    /// A unique identifier for the gender field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gender")]
    public string? Gender { get; init; }

    /// <summary>
    /// A unique identifier for the phone number field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumber")]
    public string? PhoneNumber { get; init; }

    /// <summary>
    /// A unique identifier for the mobile phone number field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MobilePhoneNumber")]
    public string? MobilePhoneNumber { get; init; }

    /// <summary>
    /// A unique identifier for the home phone number field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomePhoneNumber")]
    public string? HomePhoneNumber { get; init; }

    /// <summary>
    /// A unique identifier for the business phone number field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BusinessPhoneNumber")]
    public string? BusinessPhoneNumber { get; init; }

    /// <summary>
    /// A unique identifier for the email address field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailAddress")]
    public string? EmailAddress { get; init; }

    /// <summary>
    /// A unique identifier for the personal email address field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersonalEmailAddress")]
    public string? PersonalEmailAddress { get; init; }

    /// <summary>
    /// A unique identifier for the party type field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BusinessEmailAddress")]
    public string? BusinessEmailAddress { get; init; }

    /// <summary>
    /// A unique identifier for the party type field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public string? Address { get; init; }

    /// <summary>
    /// A unique identifier for the shipping address field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShippingAddress")]
    public string? ShippingAddress { get; init; }

    /// <summary>
    /// A unique identifier for the mailing address field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MailingAddress")]
    public string? MailingAddress { get; init; }

    /// <summary>
    /// A unique identifier for the billing type field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingAddress")]
    public string? BillingAddress { get; init; }

    /// <summary>
    /// A unique identifier for the attributes field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A unique identifier for the profile type field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileType")]
    public string? ProfileType { get; init; }

    /// <summary>
    /// A unique identifier for the engagement preferences field to be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngagementPreferences")]
    public string? EngagementPreferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldSourceProfileIds? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountNumber.ValueEquals(other.AccountNumber)
            && AdditionalInformation.ValueEquals(other.AdditionalInformation)
            && PartyType.ValueEquals(other.PartyType)
            && BusinessName.ValueEquals(other.BusinessName)
            && FirstName.ValueEquals(other.FirstName)
            && MiddleName.ValueEquals(other.MiddleName)
            && LastName.ValueEquals(other.LastName)
            && BirthDate.ValueEquals(other.BirthDate)
            && Gender.ValueEquals(other.Gender)
            && PhoneNumber.ValueEquals(other.PhoneNumber)
            && MobilePhoneNumber.ValueEquals(other.MobilePhoneNumber)
            && HomePhoneNumber.ValueEquals(other.HomePhoneNumber)
            && BusinessPhoneNumber.ValueEquals(other.BusinessPhoneNumber)
            && EmailAddress.ValueEquals(other.EmailAddress)
            && PersonalEmailAddress.ValueEquals(other.PersonalEmailAddress)
            && BusinessEmailAddress.ValueEquals(other.BusinessEmailAddress)
            && Address.ValueEquals(other.Address)
            && ShippingAddress.ValueEquals(other.ShippingAddress)
            && MailingAddress.ValueEquals(other.MailingAddress)
            && BillingAddress.ValueEquals(other.BillingAddress)
            && Attributes.ValueEquals(other.Attributes)
            && ProfileType.ValueEquals(other.ProfileType)
            && EngagementPreferences.ValueEquals(other.EngagementPreferences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountNumber);
        hash.AddValue(AdditionalInformation);
        hash.AddValue(PartyType);
        hash.AddValue(BusinessName);
        hash.AddValue(FirstName);
        hash.AddValue(MiddleName);
        hash.AddValue(LastName);
        hash.AddValue(BirthDate);
        hash.AddValue(Gender);
        hash.AddValue(PhoneNumber);
        hash.AddValue(MobilePhoneNumber);
        hash.AddValue(HomePhoneNumber);
        hash.AddValue(BusinessPhoneNumber);
        hash.AddValue(EmailAddress);
        hash.AddValue(PersonalEmailAddress);
        hash.AddValue(BusinessEmailAddress);
        hash.AddValue(Address);
        hash.AddValue(ShippingAddress);
        hash.AddValue(MailingAddress);
        hash.AddValue(BillingAddress);
        hash.AddValue(Attributes);
        hash.AddValue(ProfileType);
        hash.AddValue(EngagementPreferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
