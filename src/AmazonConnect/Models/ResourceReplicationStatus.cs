using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ResourceReplicationStatus
{
    /// <summary>
    /// The Amazon Web Services Region that the replication status applies to.
    /// </summary>
    [JsonPropertyName("Region")]
    public required string Region
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The replication status of the resource type in the Region, such as ENABLED, BLOCKED, or DISABLED.
    /// </summary>
    [JsonPropertyName("Status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
