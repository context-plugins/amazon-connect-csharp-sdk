using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationAnswerOutput
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public EvaluationAnswerData? Value { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SystemSuggestedValue")]
    public EvaluationAnswerData? SystemSuggestedValue { get; init; }

    /// <summary>
    /// Automation suggested answers for the questions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuggestedAnswers")]
    public IReadOnlyList<EvaluationSuggestedAnswer>? SuggestedAnswers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationAnswerOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Value.ValueEquals(other.Value)
            && SystemSuggestedValue.ValueEquals(other.SystemSuggestedValue)
            && SuggestedAnswers.ValueEquals(other.SuggestedAnswers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Value);
        hash.AddValue(SystemSuggestedValue);
        hash.AddValue(SuggestedAnswers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
