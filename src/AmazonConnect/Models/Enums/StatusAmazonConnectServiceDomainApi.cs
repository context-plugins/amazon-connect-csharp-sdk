using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// PENDING The first status after configuration a rule-based matching rule. If it is an existing domain, the rule-based Identity Resolution waits one hour before creating the matching rule. If it is a new domain, the system will skip the PENDING stage. IN_PROGRESS The system is creating the rule-based matching rule. Under this status, the system is evaluating the existing data and you can no longer change the Rule-based matching configuration. ACTIVE The rule is ready to use. You can change the rule a day after the status is in ACTIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceDomainApi>))]
public sealed class StatusAmazonConnectServiceDomainApi : OpenStringEnum<StatusAmazonConnectServiceDomainApi>
{
    private StatusAmazonConnectServiceDomainApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceDomainApi Pending = new("PENDING");

    public static readonly StatusAmazonConnectServiceDomainApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonConnectServiceDomainApi Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onInProgress, Action onActive, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
