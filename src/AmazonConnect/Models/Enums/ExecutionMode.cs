using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The mode for data import/export execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionMode>))]
public sealed class ExecutionMode : OpenStringEnum<ExecutionMode>
{
    private ExecutionMode(string value) : base(value)
    {
    }

    public static readonly ExecutionMode OnDemand = new("ON_DEMAND");

    public static readonly ExecutionMode Scheduled = new("SCHEDULED");

    public TResult Match<TResult>(Func<TResult> onOnDemand,
        Func<TResult> onScheduled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemand => onOnDemand(),
            _ when this == Scheduled => onScheduled(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemand, Action onScheduled, Action<string> otherwise)
    {
        if (this == OnDemand) onOnDemand();
        else if (this == Scheduled) onScheduled();
        else otherwise(Value);
    }
}
