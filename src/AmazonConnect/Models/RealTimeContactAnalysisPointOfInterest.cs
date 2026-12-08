using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RealTimeContactAnalysisPointOfInterest
{
    /// <summary>
    /// List of the transcript items (segments) that are associated with a given point of interest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TranscriptItems")]
    public IReadOnlyList<RealTimeContactAnalysisTranscriptItemWithCharacterOffsets>? TranscriptItems { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RealTimeContactAnalysisPointOfInterest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TranscriptItems.ValueEquals(other.TranscriptItems)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TranscriptItems);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
