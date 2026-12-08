using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The desired behavior for failed message processing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureMode>))]
public sealed class FailureMode : OpenStringEnum<FailureMode>
{
    private FailureMode(string value) : base(value)
    {
    }

    public static readonly FailureMode DeliverUnprocessedMessage = new("DELIVER_UNPROCESSED_MESSAGE");

    public static readonly FailureMode DoNotDeliverUnprocessedMessage = new("DO_NOT_DELIVER_UNPROCESSED_MESSAGE");

    public TResult Match<TResult>(Func<TResult> onDeliverUnprocessedMessage,
        Func<TResult> onDoNotDeliverUnprocessedMessage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DeliverUnprocessedMessage => onDeliverUnprocessedMessage(),
            _ when this == DoNotDeliverUnprocessedMessage => onDoNotDeliverUnprocessedMessage(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeliverUnprocessedMessage,
        Action onDoNotDeliverUnprocessedMessage,
        Action<string> otherwise)
    {
        if (this == DeliverUnprocessedMessage) onDeliverUnprocessedMessage();
        else if (this == DoNotDeliverUnprocessedMessage) onDoNotDeliverUnprocessedMessage();
        else otherwise(Value);
    }
}
