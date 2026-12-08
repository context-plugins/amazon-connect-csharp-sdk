using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record PhoneNumberConfigAmazonConnectServiceUsersApi
{
    /// <summary>
    /// The channel for this phone number configuration. Only VOICE is supported for this data type.
    /// </summary>
    [JsonPropertyName("Channel")]
    public required ChannelPhoneNumberConfig Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The phone type. Valid values: SOFT_PHONE, DESK_PHONE.
    /// </summary>
    [JsonPropertyName("PhoneType")]
    public required PhoneTypePhoneNumberConfig PhoneType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The phone number for the user's desk phone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumber")]
    public string? PhoneNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
