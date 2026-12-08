using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The contactId chosen for rehydration depends on the type chosen. ENTIRE_PAST_SESSION: Rehydrates a chat from the most recently terminated past chat contact of the specified past ended chat session. To use this type, provide the initialContactId of the past ended chat session in the sourceContactId field. In this type, Connect Customer determines what the most recent chat contact on the past ended chat session and uses it to start a persistent chat. FROM_SEGMENT: Rehydrates a chat from the specified past chat contact provided in the sourceContactId field. The actual contactId used for rehydrati
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RehydrationTypeContactPersistentContactAssociationRequest>))]
public sealed class RehydrationTypeContactPersistentContactAssociationRequest : OpenStringEnum<RehydrationTypeContactPersistentContactAssociationRequest>
{
    private RehydrationTypeContactPersistentContactAssociationRequest(string value) : base(value)
    {
    }

    public static readonly RehydrationTypeContactPersistentContactAssociationRequest EntirePastSession = new(
        "ENTIRE_PAST_SESSION");

    public static readonly RehydrationTypeContactPersistentContactAssociationRequest FromSegment = new("FROM_SEGMENT");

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
