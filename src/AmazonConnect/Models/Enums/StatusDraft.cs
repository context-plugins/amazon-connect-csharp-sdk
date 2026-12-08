using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the contact evaluation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDraft>))]
public sealed class StatusDraft : OpenStringEnum<StatusDraft>
{
    private StatusDraft(string value) : base(value)
    {
    }

    public static readonly StatusDraft Draft = new("DRAFT");

    public static readonly StatusDraft Submitted = new("SUBMITTED");

    public static readonly StatusDraft ReviewRequested = new("REVIEW_REQUESTED");

    public static readonly StatusDraft UnderReview = new("UNDER_REVIEW");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onSubmitted,
        Func<TResult> onReviewRequested,
        Func<TResult> onUnderReview,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Submitted => onSubmitted(),
            _ when this == ReviewRequested => onReviewRequested(),
            _ when this == UnderReview => onUnderReview(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onSubmitted,
        Action onReviewRequested,
        Action onUnderReview,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Submitted) onSubmitted();
        else if (this == ReviewRequested) onReviewRequested();
        else if (this == UnderReview) onUnderReview();
        else otherwise(Value);
    }
}
