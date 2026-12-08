using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RoutingProfilesDefaultOutboundQueueRequest
{
    /// <summary>
    /// The identifier for the default outbound queue.
    /// </summary>
    [JsonPropertyName("DefaultOutboundQueueId")]
    public required string DefaultOutboundQueueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
