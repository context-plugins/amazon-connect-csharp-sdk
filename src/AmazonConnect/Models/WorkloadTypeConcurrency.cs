using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record WorkloadTypeConcurrency
{
    /// <summary>
    /// The value of the workload type.
    /// </summary>
    [JsonPropertyName("WorkloadType")]
    public required string WorkloadType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of contacts an agent can handle simultaneously for a specific channel and workload type combination. Valid Range for VOICE: Minimum value of 1. Maximum value of 1. Valid Range for CHAT: Minimum value of 1. Maximum value of 10. Valid Range for TASK: Minimum value of 1. Maximum value of 10.
    /// </summary>
    [JsonPropertyName("Concurrency")]
    public required int Concurrency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossChannelWorkloadBehavior")]
    public CrossChannelWorkloadBehavior? CrossChannelWorkloadBehavior { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
