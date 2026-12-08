using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetEffectiveHoursOfOperationsResponse
{
    /// <summary>
    /// Information about the effective hours of operations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EffectiveHoursOfOperationList")]
    public IReadOnlyList<EffectiveHoursOfOperations>? EffectiveHoursOfOperationList { get; init; }

    /// <summary>
    /// Information about override configurations applied to the base hours of operation to calculate the effective hours. For more information about how override types are applied, see Build your list of overrides in the Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EffectiveOverrideHoursList")]
    public IReadOnlyList<EffectiveOverrideHours>? EffectiveOverrideHoursList { get; init; }

    /// <summary>
    /// The time zone for the hours of operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeZone")]
    public string? TimeZone { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEffectiveHoursOfOperationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EffectiveHoursOfOperationList.ValueEquals(other.EffectiveHoursOfOperationList)
            && EffectiveOverrideHoursList.ValueEquals(other.EffectiveOverrideHoursList)
            && TimeZone.ValueEquals(other.TimeZone)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EffectiveHoursOfOperationList);
        hash.AddValue(EffectiveOverrideHoursList);
        hash.AddValue(TimeZone);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
