using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationGenAiAnswerAnalysisDetails
{
    /// <summary>
    /// Generative AI automation answer justification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Justification")]
    public string? Justification { get; init; }

    /// <summary>
    /// Generative AI automation answer analysis points of interest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsOfInterest")]
    public IReadOnlyList<EvaluationTranscriptPointOfInterest>? PointsOfInterest { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationGenAiAnswerAnalysisDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Justification.ValueEquals(other.Justification)
            && PointsOfInterest.ValueEquals(other.PointsOfInterest)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Justification);
        hash.AddValue(PointsOfInterest);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
