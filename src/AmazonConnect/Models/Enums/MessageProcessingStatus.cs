using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of Message Processing for the message.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageProcessingStatus>))]
public sealed class MessageProcessingStatus : OpenStringEnum<MessageProcessingStatus>
{
    private MessageProcessingStatus(string value) : base(value)
    {
    }

    public static readonly MessageProcessingStatus Processing = new("PROCESSING");

    public static readonly MessageProcessingStatus Failed = new("FAILED");

    public static readonly MessageProcessingStatus Rejected = new("REJECTED");

    public TResult Match<TResult>(Func<TResult> onProcessing,
        Func<TResult> onFailed,
        Func<TResult> onRejected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Processing => onProcessing(),
            _ when this == Failed => onFailed(),
            _ when this == Rejected => onRejected(),
            _ => otherwise(Value)
        };

    public void Match(Action onProcessing, Action onFailed, Action onRejected, Action<string> otherwise)
    {
        if (this == Processing) onProcessing();
        else if (this == Failed) onFailed();
        else if (this == Rejected) onRejected();
        else otherwise(Value);
    }
}
