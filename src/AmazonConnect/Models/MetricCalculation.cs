using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record MetricCalculation
{
    /// <summary>
    /// The list of component metrics referenced in the calculation formula. Each component has an alias used in the formula expression.
    /// </summary>
    [JsonPropertyName("CalculationComponents")]
    public required IReadOnlyList<CalculationComponent> CalculationComponents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The formula expression that defines how the metric is calculated. Uses component aliases (for example, 100 * SUM(M1) / SUM(M2)).
    /// </summary>
    [JsonPropertyName("Calculation")]
    public required string Calculation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricCalculation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CalculationComponents.ValueEquals(other.CalculationComponents)
            && Calculation.ValueEquals(other.Calculation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CalculationComponents);
        hash.AddValue(Calculation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
