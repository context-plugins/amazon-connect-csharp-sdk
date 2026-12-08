using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record PhoneNumberQuickConnectConfig
{
    /// <summary>
    /// The phone number in E.164 format.
    /// </summary>
    [JsonPropertyName("PhoneNumber")]
    public required string PhoneNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
