using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The current status of the query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetSegmentEstimateResponse>))]
public sealed class StatusGetSegmentEstimateResponse : OpenStringEnum<StatusGetSegmentEstimateResponse>
{
    private StatusGetSegmentEstimateResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetSegmentEstimateResponse Running = new("RUNNING");

    public static readonly StatusGetSegmentEstimateResponse Succeeded = new("SUCCEEDED");

    public static readonly StatusGetSegmentEstimateResponse Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onSucceeded, Action onFailed, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
