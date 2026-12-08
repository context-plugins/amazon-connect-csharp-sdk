using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RealTimeContactAnalysisExtractedInformationValue
{
    /// <summary>
    /// The text content of the extracted value.
    /// </summary>
    [JsonPropertyName("Content")]
    public required string Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The sections in the conversation that indicate where the extracted value was found.
    /// </summary>
    [JsonPropertyName("PointsOfInterest")]
    public required IReadOnlyList<RealTimeContactAnalysisTranscriptItemWithCharacterOffsets> PointsOfInterest
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RealTimeContactAnalysisExtractedInformationValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Content.ValueEquals(other.Content)
            && PointsOfInterest.ValueEquals(other.PointsOfInterest)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Content);
        hash.AddValue(PointsOfInterest);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
