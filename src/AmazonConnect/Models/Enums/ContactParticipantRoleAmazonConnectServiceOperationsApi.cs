using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Role of a contact participant in the evaluation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContactParticipantRoleAmazonConnectServiceOperationsApi>))]
public sealed class ContactParticipantRoleAmazonConnectServiceOperationsApi : OpenStringEnum<ContactParticipantRoleAmazonConnectServiceOperationsApi>
{
    private ContactParticipantRoleAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly ContactParticipantRoleAmazonConnectServiceOperationsApi Agent = new("AGENT");

    public static readonly ContactParticipantRoleAmazonConnectServiceOperationsApi System = new("SYSTEM");

    public static readonly ContactParticipantRoleAmazonConnectServiceOperationsApi CustomBot = new("CUSTOM_BOT");

    public static readonly ContactParticipantRoleAmazonConnectServiceOperationsApi Customer = new("CUSTOMER");

    public TResult Match<TResult>(Func<TResult> onAgent,
        Func<TResult> onSystem,
        Func<TResult> onCustomBot,
        Func<TResult> onCustomer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Agent => onAgent(),
            _ when this == System => onSystem(),
            _ when this == CustomBot => onCustomBot(),
            _ when this == Customer => onCustomer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAgent, Action onSystem, Action onCustomBot, Action onCustomer, Action<string> otherwise)
    {
        if (this == Agent) onAgent();
        else if (this == System) onSystem();
        else if (this == CustomBot) onCustomBot();
        else if (this == Customer) onCustomer();
        else otherwise(Value);
    }
}
