using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The role of the participant being added.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParticipantRoleParticipantDetailsToAdd>))]
public sealed class ParticipantRoleParticipantDetailsToAdd : OpenStringEnum<ParticipantRoleParticipantDetailsToAdd>
{
    private ParticipantRoleParticipantDetailsToAdd(string value) : base(value)
    {
    }

    public static readonly ParticipantRoleParticipantDetailsToAdd Agent = new("AGENT");

    public static readonly ParticipantRoleParticipantDetailsToAdd Customer = new("CUSTOMER");

    public static readonly ParticipantRoleParticipantDetailsToAdd System = new("SYSTEM");

    public static readonly ParticipantRoleParticipantDetailsToAdd CustomBot = new("CUSTOM_BOT");

    public static readonly ParticipantRoleParticipantDetailsToAdd Supervisor = new("SUPERVISOR");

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
