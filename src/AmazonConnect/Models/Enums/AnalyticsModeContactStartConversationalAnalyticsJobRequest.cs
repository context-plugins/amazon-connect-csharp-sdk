using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AnalyticsModeContactStartConversationalAnalyticsJobRequest>))]
public sealed class AnalyticsModeContactStartConversationalAnalyticsJobRequest : OpenStringEnum<AnalyticsModeContactStartConversationalAnalyticsJobRequest>
{
    private AnalyticsModeContactStartConversationalAnalyticsJobRequest(string value) : base(value)
    {
    }

    public static readonly AnalyticsModeContactStartConversationalAnalyticsJobRequest PostContact = new("PostContact");

    public static readonly AnalyticsModeContactStartConversationalAnalyticsJobRequest RealTime = new("RealTime");

    public static readonly AnalyticsModeContactStartConversationalAnalyticsJobRequest ContactLens = new("ContactLens");

    public static readonly AnalyticsModeContactStartConversationalAnalyticsJobRequest AutomatedInteraction = new(
        "AutomatedInteraction");

    public TResult Match<TResult>(Func<TResult> onPostContact,
        Func<TResult> onRealTime,
        Func<TResult> onContactLens,
        Func<TResult> onAutomatedInteraction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PostContact => onPostContact(),
            _ when this == RealTime => onRealTime(),
            _ when this == ContactLens => onContactLens(),
            _ when this == AutomatedInteraction => onAutomatedInteraction(),
            _ => otherwise(Value)
        };

    public void Match(Action onPostContact,
        Action onRealTime,
        Action onContactLens,
        Action onAutomatedInteraction,
        Action<string> otherwise)
    {
        if (this == PostContact) onPostContact();
        else if (this == RealTime) onRealTime();
        else if (this == ContactLens) onContactLens();
        else if (this == AutomatedInteraction) onAutomatedInteraction();
        else otherwise(Value);
    }
}
