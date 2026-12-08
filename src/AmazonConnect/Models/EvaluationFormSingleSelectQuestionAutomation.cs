using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormSingleSelectQuestionAutomation
{
    /// <summary>
    /// The automation options of the single select question.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public IReadOnlyList<EvaluationFormSingleSelectQuestionAutomationOption>? Options { get; init; }

    /// <summary>
    /// The identifier of the default answer option, when none of the automation options match the criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultOptionRefId")]
    public string? DefaultOptionRefId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnswerSource")]
    public EvaluationFormQuestionAutomationAnswerSource? AnswerSource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormSingleSelectQuestionAutomation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Options.ValueEquals(other.Options)
            && DefaultOptionRefId.ValueEquals(other.DefaultOptionRefId)
            && AnswerSource.ValueEquals(other.AnswerSource)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Options);
        hash.AddValue(DefaultOptionRefId);
        hash.AddValue(AnswerSource);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
