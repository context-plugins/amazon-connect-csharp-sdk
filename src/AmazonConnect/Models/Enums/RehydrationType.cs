using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The contactId that is used for rehydration depends on the rehydration type. RehydrationType is required for persistent chat. ENTIRE_PAST_SESSION: Rehydrates a chat from the most recently terminated past chat contact of the specified past ended chat session. To use this type, provide the initialContactId of the past ended chat session in the sourceContactId field. In this type, Connect Customer determines the most recent chat contact on the specified chat session that has ended, and uses it to start a persistent chat. FROM_SEGMENT: Rehydrates a chat from the past chat contact that is specified
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RehydrationType>))]
public sealed class RehydrationType : OpenStringEnum<RehydrationType>
{
    private RehydrationType(string value) : base(value)
    {
    }

    public static readonly RehydrationType EntirePastSession = new("ENTIRE_PAST_SESSION");

    public static readonly RehydrationType FromSegment = new("FROM_SEGMENT");

    public TResult Match<TResult>(Func<TResult> onEntirePastSession,
        Func<TResult> onFromSegment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EntirePastSession => onEntirePastSession(),
            _ when this == FromSegment => onFromSegment(),
            _ => otherwise(Value)
        };

    public void Match(Action onEntirePastSession, Action onFromSegment, Action<string> otherwise)
    {
        if (this == EntirePastSession) onEntirePastSession();
        else if (this == FromSegment) onFromSegment();
        else otherwise(Value);
    }
}
