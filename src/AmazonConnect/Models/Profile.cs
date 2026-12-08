using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record Profile
{
    /// <summary>
    /// The unique identifier of a customer profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileId")]
    public string? ProfileId { get; init; }

    /// <summary>
    /// An account number that you have assigned to the customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountNumber")]
    public string? AccountNumber { get; init; }

    /// <summary>
    /// Any additional information relevant to the customer’s profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalInformation")]
    public string? AdditionalInformation { get; init; }

    /// <summary>
    /// The type of profile used to describe the customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartyType")]
    public PartyType? PartyType { get; init; }

    /// <summary>
    /// The name of the customer’s business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BusinessName")]
    public string? BusinessName { get; init; }

    /// <summary>
    /// The customer’s first name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The customer’s middle name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MiddleName")]
    public string? MiddleName { get; init; }

    /// <summary>
    /// The customer’s last name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// The customer’s birth date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthDate")]
    public string? BirthDate { get; init; }

    /// <summary>
    /// The gender with which the customer identifies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gender")]
    public Gender? Gender { get; init; }

    /// <summary>
    /// The customer's phone number, which has not been specified as a mobile, home, or business number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumber")]
    public string? PhoneNumber { get; init; }

    /// <summary>
    /// The customer’s mobile phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MobilePhoneNumber")]
    public string? MobilePhoneNumber { get; init; }

    /// <summary>
    /// The customer’s home phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomePhoneNumber")]
    public string? HomePhoneNumber { get; init; }

    /// <summary>
    /// The customer’s home phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BusinessPhoneNumber")]
    public string? BusinessPhoneNumber { get; init; }

    /// <summary>
    /// The customer’s email address, which has not been specified as a personal or business address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailAddress")]
    public string? EmailAddress { get; init; }

    /// <summary>
    /// The customer’s personal email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersonalEmailAddress")]
    public string? PersonalEmailAddress { get; init; }

    /// <summary>
    /// The customer’s business email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BusinessEmailAddress")]
    public string? BusinessEmailAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public Address? Address { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShippingAddress")]
    public Address? ShippingAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MailingAddress")]
    public Address? MailingAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingAddress")]
    public Address? BillingAddress { get; init; }

    /// <summary>
    /// A key value pair of attributes of a customer profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A list of items used to find a profile returned in a SearchProfiles response. An item is a key-value(s) pair that matches an attribute in the profile. If the optional AdditionalSearchKeys parameter was included in the SearchProfiles request, the FoundByItems list should be interpreted based on the LogicalOperator used in the request: AND - The profile included in the response matched all of the search keys specified in the request. The FoundByItems will include all of the key-value(s) pairs that were specified in the request (as this is a requirement of AND search logic). OR - The profile incl
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FoundByItems")]
    public IReadOnlyList<FoundByKeyValue>? FoundByItems { get; init; }

    /// <summary>
    /// An alternative to PartyType which accepts any string as input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartyTypeString")]
    public string? PartyTypeString { get; init; }

    /// <summary>
    /// An alternative to Gender which accepts any string as input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GenderString")]
    public string? GenderString { get; init; }

    /// <summary>
    /// The type of the profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileType")]
    public ProfileType? ProfileType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngagementPreferences")]
    public EngagementPreferences? EngagementPreferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Profile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProfileId.ValueEquals(other.ProfileId)
            && AccountNumber.ValueEquals(other.AccountNumber)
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
            && FoundByItems.ValueEquals(other.FoundByItems)
            && PartyTypeString.ValueEquals(other.PartyTypeString)
            && GenderString.ValueEquals(other.GenderString)
            && ProfileType.ValueEquals(other.ProfileType)
            && EngagementPreferences.ValueEquals(other.EngagementPreferences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProfileId);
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
        hash.AddValue(FoundByItems);
        hash.AddValue(PartyTypeString);
        hash.AddValue(GenderString);
        hash.AddValue(ProfileType);
        hash.AddValue(EngagementPreferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
