using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationReviewConfiguration
{
    /// <summary>
    /// List of recipients who should be notified when a review is requested.
    /// </summary>
    [JsonPropertyName("ReviewNotificationRecipients")]
    public required IReadOnlyList<EvaluationReviewNotificationRecipient> ReviewNotificationRecipients
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of days during which a request for review can be submitted for evaluations created from this form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EligibilityDays")]
    public int? EligibilityDays { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationReviewConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReviewNotificationRecipients.ValueEquals(other.ReviewNotificationRecipients)
            && EligibilityDays.ValueEquals(other.EligibilityDays)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReviewNotificationRecipients);
        hash.AddValue(EligibilityDays);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
