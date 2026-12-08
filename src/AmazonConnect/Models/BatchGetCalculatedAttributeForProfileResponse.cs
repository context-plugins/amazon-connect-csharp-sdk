using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record BatchGetCalculatedAttributeForProfileResponse
{
    /// <summary>
    /// List of errors for calculated attribute values that could not be retrieved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Errors")]
    public IReadOnlyList<BatchGetCalculatedAttributeForProfileError>? Errors { get; init; }

    /// <summary>
    /// List of calculated attribute values retrieved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CalculatedAttributeValues")]
    public IReadOnlyList<CalculatedAttributeValue>? CalculatedAttributeValues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConditionOverrides")]
    public ConditionOverrides? ConditionOverrides { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetCalculatedAttributeForProfileResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Errors.ValueEquals(other.Errors)
            && CalculatedAttributeValues.ValueEquals(other.CalculatedAttributeValues)
            && ConditionOverrides.ValueEquals(other.ConditionOverrides)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Errors);
        hash.AddValue(CalculatedAttributeValues);
        hash.AddValue(ConditionOverrides);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
