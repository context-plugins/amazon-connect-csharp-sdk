using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ParticipantAuthenticationUrlRequest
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

    /// <summary>
    /// The URL where the customer will be redirected after Amazon Cognito authorizes the user.
    /// </summary>
    [JsonPropertyName("RedirectUri")]
    public required string RedirectUri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
