using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The role of the participant in the chat conversation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParticipantRole>))]
public sealed class ParticipantRole : OpenStringEnum<ParticipantRole>
{
    private ParticipantRole(string value) : base(value)
    {
    }

    public static readonly ParticipantRole Customer = new("CUSTOMER");

    public static readonly ParticipantRole Agent = new("AGENT");

    public TResult Match<TResult>(Func<TResult> onCustomer, Func<TResult> onAgent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Customer => onCustomer(),
            _ when this == Agent => onAgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomer, Action onAgent, Action<string> otherwise)
    {
        if (this == Customer) onCustomer();
        else if (this == Agent) onAgent();
        else otherwise(Value);
    }
}
