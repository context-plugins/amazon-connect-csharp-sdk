using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationReviewMetadata
{
    /// <summary>
    /// The unique identifier for the evaluation review.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReviewId")]
    public string? ReviewId { get; init; }

    /// <summary>
    /// The timestamp when the evaluation review was requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedTime")]
    public DateTimeOffset? RequestedTime { get; init; }

    /// <summary>
    /// The user who requested the evaluation review.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedBy")]
    public string? RequestedBy { get; init; }

    /// <summary>
    /// The timestamp when the evaluation review was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTime")]
    public DateTimeOffset? CreatedTime { get; init; }

    /// <summary>
    /// The user who created the evaluation review.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// Comments provided when requesting the evaluation review.
    /// </summary>
    [JsonPropertyName("ReviewRequestComments")]
    public required IReadOnlyList<EvaluationReviewRequestComment> ReviewRequestComments
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationReviewMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReviewId.ValueEquals(other.ReviewId)
            && RequestedTime.ValueEquals(other.RequestedTime)
            && RequestedBy.ValueEquals(other.RequestedBy)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && ReviewRequestComments.ValueEquals(other.ReviewRequestComments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReviewId);
        hash.AddValue(RequestedTime);
        hash.AddValue(RequestedBy);
        hash.AddValue(CreatedTime);
        hash.AddValue(CreatedBy);
        hash.AddValue(ReviewRequestComments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
