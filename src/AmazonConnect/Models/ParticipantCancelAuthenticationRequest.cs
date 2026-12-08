using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ParticipantCancelAuthenticationRequest
{
    /// <summary>
    /// The sessionId provided in the authenticationInitiated event.
    /// </summary>
    [JsonPropertyName("SessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
