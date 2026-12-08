using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The role of the participant in the chat conversation. Only CUSTOMER is currently supported. Any other values other than CUSTOMER will result in an exception (4xx error).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParticipantRoleAmazonConnectServiceOperationsApi>))]
public sealed class ParticipantRoleAmazonConnectServiceOperationsApi : OpenStringEnum<ParticipantRoleAmazonConnectServiceOperationsApi>
{
    private ParticipantRoleAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly ParticipantRoleAmazonConnectServiceOperationsApi Agent = new("AGENT");

    public static readonly ParticipantRoleAmazonConnectServiceOperationsApi Customer = new("CUSTOMER");

    public static readonly ParticipantRoleAmazonConnectServiceOperationsApi System = new("SYSTEM");

    public static readonly ParticipantRoleAmazonConnectServiceOperationsApi CustomBot = new("CUSTOM_BOT");

    public static readonly ParticipantRoleAmazonConnectServiceOperationsApi Supervisor = new("SUPERVISOR");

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
