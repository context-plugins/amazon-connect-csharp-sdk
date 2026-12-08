using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AvailableNumberSummary
{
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
