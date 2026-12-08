using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Information about the conversation participant. Following are the participant types: [Agent, Customer, Supervisor].
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParticipantType>))]
public sealed class ParticipantType : OpenStringEnum<ParticipantType>
{
    private ParticipantType(string value) : base(value)
    {
    }

    public static readonly ParticipantType All = new("ALL");

    public static readonly ParticipantType Manager = new("MANAGER");

    public static readonly ParticipantType Agent = new("AGENT");

    public static readonly ParticipantType Customer = new("CUSTOMER");

    public static readonly ParticipantType Thirdparty = new("THIRDPARTY");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onManager,
        Func<TResult> onAgent,
        Func<TResult> onCustomer,
        Func<TResult> onThirdparty,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Manager => onManager(),
            _ when this == Agent => onAgent(),
            _ when this == Customer => onCustomer(),
            _ when this == Thirdparty => onThirdparty(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onManager,
        Action onAgent,
        Action onCustomer,
        Action onThirdparty,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Manager) onManager();
        else if (this == Agent) onAgent();
        else if (this == Customer) onCustomer();
        else if (this == Thirdparty) onThirdparty();
        else otherwise(Value);
    }
}
