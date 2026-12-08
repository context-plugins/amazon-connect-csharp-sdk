using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The role of the participant. For example, is it a customer, agent, or system.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParticipantRoleSystem>))]
public sealed class ParticipantRoleSystem : OpenStringEnum<ParticipantRoleSystem>
{
    private ParticipantRoleSystem(string value) : base(value)
    {
    }

    public static readonly ParticipantRoleSystem Agent = new("AGENT");

    public static readonly ParticipantRoleSystem Customer = new("CUSTOMER");

    public static readonly ParticipantRoleSystem System = new("SYSTEM");

    public static readonly ParticipantRoleSystem CustomBot = new("CUSTOM_BOT");

    public static readonly ParticipantRoleSystem Supervisor = new("SUPERVISOR");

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
