using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record MetricFilterV2
{
    /// <summary>
    /// The key to use for filtering data. Valid metric filter keys: ANSWERING_MACHINE_DETECTION_STATUS CASE_STATUS DISCONNECT_REASON FLOWS_ACTION_IDENTIFIER FLOWS_NEXT_ACTION_IDENTIFIER FLOWS_OUTCOME_TYPE FLOWS_RESOURCE_TYPE INITIATION_METHOD
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricFilterKey")]
    public string? MetricFilterKey { get; init; }

    /// <summary>
    /// The values to use for filtering data. Values for metric-level filters can be either a fixed set of values or a customized list, depending on the use case. For valid values of metric-level filters INITIATION_METHOD, DISCONNECT_REASON, and ANSWERING_MACHINE_DETECTION_STATUS, see ContactTraceRecord in the Connect Customer Administrator Guide. For valid values of the metric-level filter FLOWS_OUTCOME_TYPE, see the description for the Flow outcome metric in the Connect Customer Administrator Guide. For valid values of the metric-level filter BOT_CONVERSATION_OUTCOME_TYPE, see the description for th
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricFilterValues")]
    public IReadOnlyList<string>? MetricFilterValues { get; init; }

    /// <summary>
    /// If set to true, the API response contains results that filter out the results matched by the metric-level filters condition. By default, Negate is set to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Negate")]
    public bool? Negate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricFilterV2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetricFilterKey.ValueEquals(other.MetricFilterKey)
            && MetricFilterValues.ValueEquals(other.MetricFilterValues)
            && Negate.ValueEquals(other.Negate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetricFilterKey);
        hash.AddValue(MetricFilterValues);
        hash.AddValue(Negate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
