using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ContactConfiguration
{
    /// <summary>
    /// The identifier of the contact within the Amazon Connect instance.
    /// </summary>
    [JsonPropertyName("ContactId")]
    public required string ContactId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The role of the participant in the chat conversation. Only CUSTOMER is currently supported. Any other values other than CUSTOMER will result in an exception (4xx error).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParticipantRole")]
    public ParticipantRoleAmazonConnectServiceOperationsApi? ParticipantRole { get; init; }

    /// <summary>
    /// Whether to include raw connect message in the push notification payload. Default is False.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeRawMessage")]
    public bool? IncludeRawMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
