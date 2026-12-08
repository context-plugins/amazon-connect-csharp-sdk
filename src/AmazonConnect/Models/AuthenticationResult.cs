using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AuthenticationResult
{
    /// <summary>
    /// The unique identifier for this authentication result. Because there can be multiple authentications for a given session, this field helps to identify if the returned result is from a previous streaming activity or a new result. Note that in absence of any new streaming activity, AcceptanceThreshold changes, or SpeakerId changes, Voice ID always returns cached Authentication Result for this API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationResultId")]
    public string? AuthenticationResultId { get; init; }

    /// <summary>
    /// A timestamp of when audio aggregation started for this authentication result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioAggregationStartedAt")]
    public DateTimeOffset? AudioAggregationStartedAt { get; init; }

    /// <summary>
    /// A timestamp of when audio aggregation ended for this authentication result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioAggregationEndedAt")]
    public DateTimeOffset? AudioAggregationEndedAt { get; init; }

    /// <summary>
    /// The client-provided identifier for the speaker whose authentication result is produced. Only present if a SpeakerId is provided for the session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerSpeakerId")]
    public string? CustomerSpeakerId { get; init; }

    /// <summary>
    /// The service-generated identifier for the speaker whose authentication result is produced.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GeneratedSpeakerId")]
    public string? GeneratedSpeakerId { get; init; }

    /// <summary>
    /// The authentication decision produced by Voice ID, processed against the current session state and streamed audio of the speaker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Decision")]
    public string? Decision { get; init; }

    /// <summary>
    /// The authentication score for the speaker whose authentication result is produced. This value is only present if the authentication decision is either ACCEPT or REJECT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public int? Score { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configuration")]
    public AuthenticationConfiguration? Configuration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
