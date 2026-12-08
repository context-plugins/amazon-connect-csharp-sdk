using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormQuestionScoringConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsConfiguration")]
    public QuestionPointsConfiguration? PointsConfiguration { get; init; }

    /// <summary>
    /// The flag to exclude the question from scoring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsExcludedFromScoring")]
    public bool? IsExcludedFromScoring { get; init; }

    /// <summary>
    /// The score thresholds for performance categories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreThresholds")]
    public IReadOnlyList<EvaluationFormScoreThreshold>? ScoreThresholds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormQuestionScoringConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PointsConfiguration.ValueEquals(other.PointsConfiguration)
            && IsExcludedFromScoring.ValueEquals(other.IsExcludedFromScoring)
            && ScoreThresholds.ValueEquals(other.ScoreThresholds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PointsConfiguration);
        hash.AddValue(IsExcludedFromScoring);
        hash.AddValue(ScoreThresholds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
