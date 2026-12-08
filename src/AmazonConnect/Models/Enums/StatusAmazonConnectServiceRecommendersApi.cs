using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The current status of the recommender, indicating whether it is active, creating, updating, or in another state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceRecommendersApi>))]
public sealed class StatusAmazonConnectServiceRecommendersApi : OpenStringEnum<StatusAmazonConnectServiceRecommendersApi>
{
    private StatusAmazonConnectServiceRecommendersApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceRecommendersApi Pending = new("PENDING");

    public static readonly StatusAmazonConnectServiceRecommendersApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonConnectServiceRecommendersApi Active = new("ACTIVE");

    public static readonly StatusAmazonConnectServiceRecommendersApi Failed = new("FAILED");

    public static readonly StatusAmazonConnectServiceRecommendersApi Stopping = new("STOPPING");

    public static readonly StatusAmazonConnectServiceRecommendersApi Inactive = new("INACTIVE");

    public static readonly StatusAmazonConnectServiceRecommendersApi Starting = new("STARTING");

    public static readonly StatusAmazonConnectServiceRecommendersApi Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<TResult> onStopping,
        Func<TResult> onInactive,
        Func<TResult> onStarting,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ when this == Stopping => onStopping(),
            _ when this == Inactive => onInactive(),
            _ when this == Starting => onStarting(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onActive,
        Action onFailed,
        Action onStopping,
        Action onInactive,
        Action onStarting,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else if (this == Stopping) onStopping();
        else if (this == Inactive) onInactive();
        else if (this == Starting) onStarting();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
