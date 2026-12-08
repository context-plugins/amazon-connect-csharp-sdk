using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The contact interaction type for this evaluation form.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContactInteractionType>))]
public sealed class ContactInteractionType : OpenStringEnum<ContactInteractionType>
{
    private ContactInteractionType(string value) : base(value)
    {
    }

    public static readonly ContactInteractionType Agent = new("AGENT");

    public static readonly ContactInteractionType Automated = new("AUTOMATED");

    public static readonly ContactInteractionType Customer = new("CUSTOMER");

    public TResult Match<TResult>(Func<TResult> onAgent,
        Func<TResult> onAutomated,
        Func<TResult> onCustomer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Agent => onAgent(),
            _ when this == Automated => onAutomated(),
            _ when this == Customer => onCustomer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAgent, Action onAutomated, Action onCustomer, Action<string> otherwise)
    {
        if (this == Agent) onAgent();
        else if (this == Automated) onAutomated();
        else if (this == Customer) onCustomer();
        else otherwise(Value);
    }
}
