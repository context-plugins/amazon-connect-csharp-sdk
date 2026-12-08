using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EventTriggerCondition
{
    /// <summary>
    /// A list of dimensions to be evaluated for the event.
    /// </summary>
    [JsonPropertyName("EventTriggerDimensions")]
    public required IReadOnlyList<EventTriggerDimension> EventTriggerDimensions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operator used to combine multiple dimensions.
    /// </summary>
    [JsonPropertyName("LogicalOperator")]
    public required LogicalOperator LogicalOperator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventTriggerCondition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventTriggerDimensions.ValueEquals(other.EventTriggerDimensions)
            && LogicalOperator.ValueEquals(other.LogicalOperator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventTriggerDimensions);
        hash.AddValue(LogicalOperator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
