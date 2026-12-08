using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the evaluation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEvaluationSearchSummary>))]
public sealed class StatusEvaluationSearchSummary : OpenStringEnum<StatusEvaluationSearchSummary>
{
    private StatusEvaluationSearchSummary(string value) : base(value)
    {
    }

    public static readonly StatusEvaluationSearchSummary Draft = new("DRAFT");

    public static readonly StatusEvaluationSearchSummary Submitted = new("SUBMITTED");

    public static readonly StatusEvaluationSearchSummary ReviewRequested = new("REVIEW_REQUESTED");

    public static readonly StatusEvaluationSearchSummary UnderReview = new("UNDER_REVIEW");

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
