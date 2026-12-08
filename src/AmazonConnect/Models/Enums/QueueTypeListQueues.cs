using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<QueueTypeListQueues>))]
public sealed class QueueTypeListQueues : OpenStringEnum<QueueTypeListQueues>
{
    private QueueTypeListQueues(string value) : base(value)
    {
    }

    public static readonly QueueTypeListQueues Standard = new("STANDARD");

    public static readonly QueueTypeListQueues Agent = new("AGENT");

    public TResult Match<TResult>(Func<TResult> onStandard, Func<TResult> onAgent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Agent => onAgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onAgent, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Agent) onAgent();
        else otherwise(Value);
    }
}
