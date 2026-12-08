using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationContactLensAnswerAnalysisDetails
{
    /// <summary>
    /// A list of match rule categories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchedRuleCategories")]
    public IReadOnlyList<EvaluationAutomationRuleCategory>? MatchedRuleCategories { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationContactLensAnswerAnalysisDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MatchedRuleCategories.ValueEquals(other.MatchedRuleCategories)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MatchedRuleCategories);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
