using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The role of the sender. For example, is it a customer, agent, or system.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParticipantRoleAmazonConnectServiceParticipantApi>))]
public sealed class ParticipantRoleAmazonConnectServiceParticipantApi : OpenStringEnum<ParticipantRoleAmazonConnectServiceParticipantApi>
{
    private ParticipantRoleAmazonConnectServiceParticipantApi(string value) : base(value)
    {
    }

    public static readonly ParticipantRoleAmazonConnectServiceParticipantApi Agent = new("AGENT");

    public static readonly ParticipantRoleAmazonConnectServiceParticipantApi Customer = new("CUSTOMER");

    public static readonly ParticipantRoleAmazonConnectServiceParticipantApi System = new("SYSTEM");

    public static readonly ParticipantRoleAmazonConnectServiceParticipantApi CustomBot = new("CUSTOM_BOT");

    public static readonly ParticipantRoleAmazonConnectServiceParticipantApi Supervisor = new("SUPERVISOR");

    public TResult Match<TResult>(Func<TResult> onAgent,
        Func<TResult> onCustomer,
        Func<TResult> onSystem,
        Func<TResult> onCustomBot,
        Func<TResult> onSupervisor,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Agent => onAgent(),
            _ when this == Customer => onCustomer(),
            _ when this == System => onSystem(),
            _ when this == CustomBot => onCustomBot(),
            _ when this == Supervisor => onSupervisor(),
            _ => otherwise(Value)
        };

    public void Match(Action onAgent,
        Action onCustomer,
        Action onSystem,
        Action onCustomBot,
        Action onSupervisor,
        Action<string> otherwise)
    {
        if (this == Agent) onAgent();
        else if (this == Customer) onCustomer();
        else if (this == System) onSystem();
        else if (this == CustomBot) onCustomBot();
        else if (this == Supervisor) onSupervisor();
        else otherwise(Value);
    }
}
