using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RealTimeContactAnalysisSegmentCategories
{
    /// <summary>
    /// Map between the name of the matched rule and RealTimeContactAnalysisCategoryDetails.
    /// </summary>
    [JsonPropertyName("MatchedDetails")]
    public required IReadOnlyDictionary<string, RealTimeContactAnalysisCategoryDetails> MatchedDetails
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RealTimeContactAnalysisSegmentCategories? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MatchedDetails.ValueEquals(other.MatchedDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MatchedDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
