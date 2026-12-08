using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AgentContactReference
{
    /// <summary>
    /// The identifier of the contact in this instance of Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactId")]
    public string? ContactId { get; init; }

    /// <summary>
    /// The channel of the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Channel")]
    public ChannelAmazonConnectServiceMetricsApi? Channel { get; init; }

    /// <summary>
    /// How the contact was initiated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitiationMethod")]
    public InitiationMethodAmazonConnectServiceMetricsApi? InitiationMethod { get; init; }

    /// <summary>
    /// The state of the contact. When AgentContactState is set to CONNECTED_ONHOLD, StateStartTimestamp is not changed. Instead, StateStartTimestamp reflects the time the contact was CONNECTED to the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentContactState")]
    public AgentContactState? AgentContactState { get; init; }

    /// <summary>
    /// The epoch timestamp when the contact state started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateStartTimestamp")]
    public DateTimeOffset? StateStartTimestamp { get; init; }

    /// <summary>
    /// The time at which the contact was connected to an agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectedToAgentTimestamp")]
    public DateTimeOffset? ConnectedToAgentTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Queue")]
    public QueueReference? Queue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
