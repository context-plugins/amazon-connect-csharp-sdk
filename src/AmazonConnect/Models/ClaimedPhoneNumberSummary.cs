using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ClaimedPhoneNumberSummary
{
    /// <summary>
    /// A unique identifier for the phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumberId")]
    public string? PhoneNumberId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumberArn")]
    public string? PhoneNumberArn { get; init; }

    /// <summary>
    /// The phone number. Phone numbers are formatted [+] [country code] [subscriber number including area code].
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumber")]
    public string? PhoneNumber { get; init; }

    /// <summary>
    /// The ISO country code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumberCountryCode")]
    public PhoneNumberCountryCode? PhoneNumberCountryCode { get; init; }

    /// <summary>
    /// The type of phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumberType")]
    public PhoneNumberType? PhoneNumberType { get; init; }

    /// <summary>
    /// The description of the phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumberDescription")]
    public string? PhoneNumberDescription { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for Connect Customer instances or traffic distribution groups that phone number inbound traffic is routed through.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetArn")]
    public string? TargetArn { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance that phone numbers are claimed to. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource. For example, { "Tags": {"key1":"value1", "key2":"value2"} }.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumberStatus")]
    public PhoneNumberStatus? PhoneNumberStatus { get; init; }

    /// <summary>
    /// The claimed phone number ARN that was previously imported from the external service, such as Amazon Web Services End User Messaging. If it is from Amazon Web Services End User Messaging, it looks like the ARN of the phone number that was imported from Amazon Web Services End User Messaging.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePhoneNumberArn")]
    public string? SourcePhoneNumberArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClaimedPhoneNumberSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PhoneNumberId.ValueEquals(other.PhoneNumberId)
            && PhoneNumberArn.ValueEquals(other.PhoneNumberArn)
            && PhoneNumber.ValueEquals(other.PhoneNumber)
            && PhoneNumberCountryCode.ValueEquals(other.PhoneNumberCountryCode)
            && PhoneNumberType.ValueEquals(other.PhoneNumberType)
            && PhoneNumberDescription.ValueEquals(other.PhoneNumberDescription)
            && TargetArn.ValueEquals(other.TargetArn)
            && InstanceId.ValueEquals(other.InstanceId)
            && Tags.ValueEquals(other.Tags)
            && PhoneNumberStatus.ValueEquals(other.PhoneNumberStatus)
            && SourcePhoneNumberArn.ValueEquals(other.SourcePhoneNumberArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PhoneNumberId);
        hash.AddValue(PhoneNumberArn);
        hash.AddValue(PhoneNumber);
        hash.AddValue(PhoneNumberCountryCode);
        hash.AddValue(PhoneNumberType);
        hash.AddValue(PhoneNumberDescription);
        hash.AddValue(TargetArn);
        hash.AddValue(InstanceId);
        hash.AddValue(Tags);
        hash.AddValue(PhoneNumberStatus);
        hash.AddValue(SourcePhoneNumberArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
