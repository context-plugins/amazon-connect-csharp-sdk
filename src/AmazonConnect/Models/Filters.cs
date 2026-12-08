using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record Filters
{
    /// <summary>
    /// The queues to use to filter the metrics. You should specify at least one queue, and can specify up to 100 queues per request. The GetCurrentMetricsData API in particular requires a queue when you include a Filter in your request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Queues")]
    public IReadOnlyList<string>? Queues { get; init; }

    /// <summary>
    /// The channel to use to filter the metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Channels")]
    public IReadOnlyList<ChannelFilters>? Channels { get; init; }

    /// <summary>
    /// A list of up to 100 routing profile IDs or ARNs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingProfiles")]
    public IReadOnlyList<string>? RoutingProfiles { get; init; }

    /// <summary>
    /// A list of expressions as a filter, in which an expression is an object of a step in a routing criteria. Accepts filter values up to 3,000 characters in length. Filter values are case-sensitive. JSON object key order and whitespace may be arbitrary; array order and tree structure must be preserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingStepExpressions")]
    public IReadOnlyList<string>? RoutingStepExpressions { get; init; }

    /// <summary>
    /// A list of up to 50 agent status IDs or ARNs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentStatuses")]
    public IReadOnlyList<string>? AgentStatuses { get; init; }

    /// <summary>
    /// A list of up to 10 subtypes can be provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subtypes")]
    public IReadOnlyList<string>? Subtypes { get; init; }

    /// <summary>
    /// A list of up to 10 validationTestTypes can be provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationTestTypes")]
    public IReadOnlyList<string>? ValidationTestTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Filters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Queues.ValueEquals(other.Queues)
            && Channels.ValueEquals(other.Channels)
            && RoutingProfiles.ValueEquals(other.RoutingProfiles)
            && RoutingStepExpressions.ValueEquals(other.RoutingStepExpressions)
            && AgentStatuses.ValueEquals(other.AgentStatuses)
            && Subtypes.ValueEquals(other.Subtypes)
            && ValidationTestTypes.ValueEquals(other.ValidationTestTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Queues);
        hash.AddValue(Channels);
        hash.AddValue(RoutingProfiles);
        hash.AddValue(RoutingStepExpressions);
        hash.AddValue(AgentStatuses);
        hash.AddValue(Subtypes);
        hash.AddValue(ValidationTestTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
