using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ParticipantMetrics
{
    /// <summary>
    /// The Participant's ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParticipantId")]
    public string? ParticipantId { get; init; }

    /// <summary>
    /// Information about the conversation participant. Following are the participant types: [Agent, Customer, Supervisor].
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParticipantType")]
    public ParticipantType? ParticipantType { get; init; }

    /// <summary>
    /// A boolean flag indicating whether the chat conversation was abandoned by a Participant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConversationAbandon")]
    public bool? ConversationAbandon { get; init; }

    /// <summary>
    /// Number of chat messages sent by Participant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MessagesSent")]
    public int? MessagesSent { get; init; }

    /// <summary>
    /// Number of chat messages sent by Participant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumResponses")]
    public int? NumResponses { get; init; }

    /// <summary>
    /// Number of chat characters sent by Participant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MessageLengthInChars")]
    public int? MessageLengthInChars { get; init; }

    /// <summary>
    /// Total chat response time by Participant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalResponseTimeInMillis")]
    public int? TotalResponseTimeInMillis { get; init; }

    /// <summary>
    /// Maximum chat response time by Participant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResponseTimeInMillis")]
    public int? MaxResponseTimeInMillis { get; init; }

    /// <summary>
    /// Timestamp of last chat message by Participant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastMessageTimestamp")]
    public DateTimeOffset? LastMessageTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
