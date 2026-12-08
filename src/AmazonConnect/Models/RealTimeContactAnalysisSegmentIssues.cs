using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RealTimeContactAnalysisSegmentIssues
{
    /// <summary>
    /// List of the issues detected.
    /// </summary>
    [JsonPropertyName("IssuesDetected")]
    public required IReadOnlyList<RealTimeContactAnalysisIssueDetected> IssuesDetected
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RealTimeContactAnalysisSegmentIssues? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IssuesDetected.ValueEquals(other.IssuesDetected)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IssuesDetected);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
