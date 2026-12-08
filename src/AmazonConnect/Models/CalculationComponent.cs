using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CalculationComponent
{
    /// <summary>
    /// The alias used to reference this component in the calculation expression.
    /// </summary>
    [JsonPropertyName("Alias")]
    public required string Alias
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of an AWS-managed metric used in this calculation component (for example, CONTACTS_HANDLED). Mutually exclusive with MetricId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricName")]
    public string? MetricName { get; init; }

    /// <summary>
    /// The ARN of an AWS-managed metric used in this calculation component. Mutually exclusive with MetricName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricId")]
    public string? MetricId { get; init; }

    /// <summary>
    /// The filters applied to the calculation component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricFilters")]
    public IReadOnlyList<MetricFilter>? MetricFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CalculationComponent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Alias.ValueEquals(other.Alias)
            && MetricName.ValueEquals(other.MetricName)
            && MetricId.ValueEquals(other.MetricId)
            && MetricFilters.ValueEquals(other.MetricFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Alias);
        hash.AddValue(MetricName);
        hash.AddValue(MetricId);
        hash.AddValue(MetricFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
