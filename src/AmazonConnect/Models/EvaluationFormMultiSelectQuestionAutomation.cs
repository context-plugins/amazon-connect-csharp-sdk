using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormMultiSelectQuestionAutomation
{
    /// <summary>
    /// Automation options for the multi-select question.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public IReadOnlyList<EvaluationFormMultiSelectQuestionAutomationOption>? Options { get; init; }

    /// <summary>
    /// Reference IDs of default options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultOptionRefIds")]
    public IReadOnlyList<string>? DefaultOptionRefIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnswerSource")]
    public EvaluationFormQuestionAutomationAnswerSource? AnswerSource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormMultiSelectQuestionAutomation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Options.ValueEquals(other.Options)
            && DefaultOptionRefIds.ValueEquals(other.DefaultOptionRefIds)
            && AnswerSource.ValueEquals(other.AnswerSource)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Options);
        hash.AddValue(DefaultOptionRefIds);
        hash.AddValue(AnswerSource);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
