using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RealTimeContactAnalysisIssueDetected
{
    /// <summary>
    /// List of the transcript items (segments) that are associated with a given issue.
    /// </summary>
    [JsonPropertyName("TranscriptItems")]
    public required IReadOnlyList<RealTimeContactAnalysisTranscriptItemWithContent> TranscriptItems
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RealTimeContactAnalysisIssueDetected? other)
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
