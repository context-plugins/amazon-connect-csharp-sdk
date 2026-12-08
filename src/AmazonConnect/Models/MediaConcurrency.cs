using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record MediaConcurrency
{
    /// <summary>
    /// The channels that agents can handle in the Contact Control Panel (CCP).
    /// </summary>
    [JsonPropertyName("Channel")]
    public required ChannelMediaConcurrency Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of contacts an agent can have on a channel simultaneously. Valid Range for VOICE: Minimum value of 1. Maximum value of 1. Valid Range for CHAT: Minimum value of 1. Maximum value of 10. Valid Range for TASK: Minimum value of 1. Maximum value of 10.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Concurrency")]
    public int? Concurrency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossChannelBehavior")]
    public CrossChannelBehavior? CrossChannelBehavior { get; init; }

    /// <summary>
    /// Defines the list of workload type concurrency configurations for a channel. When provided, enables granular concurrency control based on workload type values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkloadTypeConcurrencies")]
    public IReadOnlyList<WorkloadTypeConcurrency>? WorkloadTypeConcurrencies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MediaConcurrency? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Channel.ValueEquals(other.Channel)
            && Concurrency.ValueEquals(other.Concurrency)
            && CrossChannelBehavior.ValueEquals(other.CrossChannelBehavior)
            && WorkloadTypeConcurrencies.ValueEquals(other.WorkloadTypeConcurrencies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Channel);
        hash.AddValue(Concurrency);
        hash.AddValue(CrossChannelBehavior);
        hash.AddValue(WorkloadTypeConcurrencies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
