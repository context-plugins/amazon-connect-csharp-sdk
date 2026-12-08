using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Type of the item: message or event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeItem>))]
public sealed class TypeItem : OpenStringEnum<TypeItem>
{
    private TypeItem(string value) : base(value)
    {
    }

    public static readonly TypeItem Typing = new("TYPING");

    public static readonly TypeItem ParticipantJoined = new("PARTICIPANT_JOINED");

    public static readonly TypeItem ParticipantLeft = new("PARTICIPANT_LEFT");

    public static readonly TypeItem ChatEnded = new("CHAT_ENDED");

    public static readonly TypeItem TransferSucceeded = new("TRANSFER_SUCCEEDED");

    public static readonly TypeItem TransferFailed = new("TRANSFER_FAILED");

    public static readonly TypeItem Message = new("MESSAGE");

    public static readonly TypeItem Event = new("EVENT");

    public static readonly TypeItem Attachment = new("ATTACHMENT");

    public static readonly TypeItem ConnectionAck = new("CONNECTION_ACK");

    public static readonly TypeItem MessageDelivered = new("MESSAGE_DELIVERED");

    public static readonly TypeItem MessageRead = new("MESSAGE_READ");

    public TResult Match<TResult>(Func<TResult> onTyping,
        Func<TResult> onParticipantJoined,
        Func<TResult> onParticipantLeft,
        Func<TResult> onChatEnded,
        Func<TResult> onTransferSucceeded,
        Func<TResult> onTransferFailed,
        Func<TResult> onMessage,
        Func<TResult> onEvent,
        Func<TResult> onAttachment,
        Func<TResult> onConnectionAck,
        Func<TResult> onMessageDelivered,
        Func<TResult> onMessageRead,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Typing => onTyping(),
            _ when this == ParticipantJoined => onParticipantJoined(),
            _ when this == ParticipantLeft => onParticipantLeft(),
            _ when this == ChatEnded => onChatEnded(),
            _ when this == TransferSucceeded => onTransferSucceeded(),
            _ when this == TransferFailed => onTransferFailed(),
            _ when this == Message => onMessage(),
            _ when this == Event => onEvent(),
            _ when this == Attachment => onAttachment(),
            _ when this == ConnectionAck => onConnectionAck(),
            _ when this == MessageDelivered => onMessageDelivered(),
            _ when this == MessageRead => onMessageRead(),
            _ => otherwise(Value)
        };

    public void Match(Action onTyping,
        Action onParticipantJoined,
        Action onParticipantLeft,
        Action onChatEnded,
        Action onTransferSucceeded,
        Action onTransferFailed,
        Action onMessage,
        Action onEvent,
        Action onAttachment,
        Action onConnectionAck,
        Action onMessageDelivered,
        Action onMessageRead,
        Action<string> otherwise)
    {
        if (this == Typing) onTyping();
        else if (this == ParticipantJoined) onParticipantJoined();
        else if (this == ParticipantLeft) onParticipantLeft();
        else if (this == ChatEnded) onChatEnded();
        else if (this == TransferSucceeded) onTransferSucceeded();
        else if (this == TransferFailed) onTransferFailed();
        else if (this == Message) onMessage();
        else if (this == Event) onEvent();
        else if (this == Attachment) onAttachment();
        else if (this == ConnectionAck) onConnectionAck();
        else if (this == MessageDelivered) onMessageDelivered();
        else if (this == MessageRead) onMessageRead();
        else otherwise(Value);
    }
}
