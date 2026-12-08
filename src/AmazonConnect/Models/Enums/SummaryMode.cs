using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SummaryMode>))]
public sealed class SummaryMode : OpenStringEnum<SummaryMode>
{
    private SummaryMode(string value) : base(value)
    {
    }

    public static readonly SummaryMode PostContact = new("PostContact");

    public static readonly SummaryMode AutomatedInteraction = new("AutomatedInteraction");

    public static readonly SummaryMode ContactChain = new("ContactChain");

    public TResult Match<TResult>(Func<TResult> onPostContact,
        Func<TResult> onAutomatedInteraction,
        Func<TResult> onContactChain,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PostContact => onPostContact(),
            _ when this == AutomatedInteraction => onAutomatedInteraction(),
            _ when this == ContactChain => onContactChain(),
            _ => otherwise(Value)
        };

    public void Match(Action onPostContact,
        Action onAutomatedInteraction,
        Action onContactChain,
        Action<string> otherwise)
    {
        if (this == PostContact) onPostContact();
        else if (this == AutomatedInteraction) onAutomatedInteraction();
        else if (this == ContactChain) onContactChain();
        else otherwise(Value);
    }
}
