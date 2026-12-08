using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreatePushNotificationRegistrationResponse
{
    /// <summary>
    /// The identifier for the registration.
    /// </summary>
    [JsonPropertyName("RegistrationId")]
    public required string RegistrationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
