using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ListRealtimeContactAnalysisSegmentsV2Response
{
    /// <summary>
    /// The channel of the contact. Only CHAT is supported. This API does not support VOICE. If you attempt to use it for the VOICE channel, an InvalidRequestException error occurs.
    /// </summary>
    [JsonPropertyName("Channel")]
    public required ChannelListRealtimeContactAnalysisSegmentsV2Response Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Status of real-time contact analysis.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusListRealtimeContactAnalysisSegmentsV2Response Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An analyzed transcript or category.
    /// </summary>
    [JsonPropertyName("Segments")]
    public required IReadOnlyList<RealtimeContactAnalysisSegment> Segments
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If there are additional results, this is the token for the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListRealtimeContactAnalysisSegmentsV2Response? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Channel.ValueEquals(other.Channel)
            && Status.ValueEquals(other.Status)
            && Segments.ValueEquals(other.Segments)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Channel);
        hash.AddValue(Status);
        hash.AddValue(Segments);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
