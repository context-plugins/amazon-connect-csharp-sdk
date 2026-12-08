using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of queue.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueueTypeCondition>))]
public sealed class QueueTypeCondition : OpenStringEnum<QueueTypeCondition>
{
    private QueueTypeCondition(string value) : base(value)
    {
    }

    public static readonly QueueTypeCondition Standard = new("STANDARD");

    public TResult Match<TResult>(Func<TResult> onStandard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else otherwise(Value);
    }
}
