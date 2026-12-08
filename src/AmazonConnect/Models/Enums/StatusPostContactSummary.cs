using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Whether the summary was successfully COMPLETED or FAILED to be generated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusPostContactSummary>))]
public sealed class StatusPostContactSummary : OpenStringEnum<StatusPostContactSummary>
{
    private StatusPostContactSummary(string value) : base(value)
    {
    }

    public static readonly StatusPostContactSummary Failed = new("FAILED");

    public static readonly StatusPostContactSummary Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onFailed, Func<TResult> onCompleted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed, Action onCompleted, Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
