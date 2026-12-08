using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RoutingProfilesAgentAvailabilityTimerRequest
{
    /// <summary>
    /// Whether agents with this routing profile will have their routing order calculated based on time since their last inbound contact or longest idle time.
    /// </summary>
    [JsonPropertyName("AgentAvailabilityTimer")]
    public required AgentAvailabilityTimer AgentAvailabilityTimer
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
