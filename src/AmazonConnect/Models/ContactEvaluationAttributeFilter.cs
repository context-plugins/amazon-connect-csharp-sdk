using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactEvaluationAttributeFilter
{
    /// <summary>
    /// A list of conditions which would be applied together with an OR condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrConditions")]
    public IReadOnlyList<ContactEvaluationAttributeAndCondition>? OrConditions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AndCondition")]
    public ContactEvaluationAttributeAndCondition? AndCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagCondition")]
    public TagCondition? TagCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactEvaluationAttributeCondition")]
    public ContactEvaluationAttributeCondition? ContactEvaluationAttributeCondition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactEvaluationAttributeFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrConditions.ValueEquals(other.OrConditions)
            && AndCondition.ValueEquals(other.AndCondition)
            && TagCondition.ValueEquals(other.TagCondition)
            && ContactEvaluationAttributeCondition.ValueEquals(other.ContactEvaluationAttributeCondition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrConditions);
        hash.AddValue(AndCondition);
        hash.AddValue(TagCondition);
        hash.AddValue(ContactEvaluationAttributeCondition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
