using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The current operational status of the recommender filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRecommenderFilterSummary>))]
public sealed class StatusRecommenderFilterSummary : OpenStringEnum<StatusRecommenderFilterSummary>
{
    private StatusRecommenderFilterSummary(string value) : base(value)
    {
    }

    public static readonly StatusRecommenderFilterSummary Active = new("ACTIVE");

    public static readonly StatusRecommenderFilterSummary Pending = new("PENDING");

    public static readonly StatusRecommenderFilterSummary InProgress = new("IN_PROGRESS");

    public static readonly StatusRecommenderFilterSummary Failed = new("FAILED");

    public static readonly StatusRecommenderFilterSummary Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onPending,
        Action onInProgress,
        Action onFailed,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
