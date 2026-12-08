using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormScoringStrategy
{
    /// <summary>
    /// The scoring mode of the evaluation form.
    /// </summary>
    [JsonPropertyName("Mode")]
    public required Mode Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scoring status of the evaluation form.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusEvaluationFormScoringStrategy Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The score thresholds for performance categories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreThresholds")]
    public IReadOnlyList<EvaluationFormScoreThreshold>? ScoreThresholds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormScoringStrategy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mode.ValueEquals(other.Mode)
            && Status.ValueEquals(other.Status)
            && ScoreThresholds.ValueEquals(other.ScoreThresholds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mode);
        hash.AddValue(Status);
        hash.AddValue(ScoreThresholds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
