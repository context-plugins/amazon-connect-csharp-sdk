using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ChatContactMetrics
{
    /// <summary>
    /// A boolean flag indicating whether multiparty chat or supervisor barge were enabled on this contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiParty")]
    public bool? MultiParty { get; init; }

    /// <summary>
    /// The number of chat messages on the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalMessages")]
    public int? TotalMessages { get; init; }

    /// <summary>
    /// The total number of bot and automated messages on a chat contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalBotMessages")]
    public int? TotalBotMessages { get; init; }

    /// <summary>
    /// The total number of characters from bot and automated messages on a chat contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalBotMessageLengthInChars")]
    public int? TotalBotMessageLengthInChars { get; init; }

    /// <summary>
    /// The time it took for a contact to end after the last customer message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConversationCloseTimeInMillis")]
    public int? ConversationCloseTimeInMillis { get; init; }

    /// <summary>
    /// The number of conversation turns in a chat contact, which represents the back-and-forth exchanges between customer and other participants.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConversationTurnCount")]
    public int? ConversationTurnCount { get; init; }

    /// <summary>
    /// The agent first response timestamp for a chat contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentFirstResponseTimestamp")]
    public DateTimeOffset? AgentFirstResponseTimestamp { get; init; }

    /// <summary>
    /// The time for an agent to respond after obtaining a chat contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentFirstResponseTimeInMillis")]
    public int? AgentFirstResponseTimeInMillis { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
