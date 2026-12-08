using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The property label of the automation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Label>))]
public sealed class Label : OpenStringEnum<Label>
{
    private Label(string value) : base(value)
    {
    }

    public static readonly Label OverallCustomerSentimentScore = new("OVERALL_CUSTOMER_SENTIMENT_SCORE");

    public static readonly Label OverallAgentSentimentScore = new("OVERALL_AGENT_SENTIMENT_SCORE");

    public static readonly Label CustomerSentimentScoreWithoutAgent = new("CUSTOMER_SENTIMENT_SCORE_WITHOUT_AGENT");

    public static readonly Label CustomerSentimentScoreWithAgent = new("CUSTOMER_SENTIMENT_SCORE_WITH_AGENT");

    public static readonly Label NonTalkTime = new("NON_TALK_TIME");

    public static readonly Label NonTalkTimePercentage = new("NON_TALK_TIME_PERCENTAGE");

    public static readonly Label NumberOfInterruptions = new("NUMBER_OF_INTERRUPTIONS");

    public static readonly Label ContactDuration = new("CONTACT_DURATION");

    public static readonly Label AgentInteractionDuration = new("AGENT_INTERACTION_DURATION");

    public static readonly Label CustomerHoldTime = new("CUSTOMER_HOLD_TIME");

    public static readonly Label LongestHoldDuration = new("LONGEST_HOLD_DURATION");

    public static readonly Label NumberOfHolds = new("NUMBER_OF_HOLDS");

    public static readonly Label AgentInteractionAndHoldDuration = new("AGENT_INTERACTION_AND_HOLD_DURATION");

    public TResult Match<TResult>(Func<TResult> onOverallCustomerSentimentScore,
        Func<TResult> onOverallAgentSentimentScore,
        Func<TResult> onCustomerSentimentScoreWithoutAgent,
        Func<TResult> onCustomerSentimentScoreWithAgent,
        Func<TResult> onNonTalkTime,
        Func<TResult> onNonTalkTimePercentage,
        Func<TResult> onNumberOfInterruptions,
        Func<TResult> onContactDuration,
        Func<TResult> onAgentInteractionDuration,
        Func<TResult> onCustomerHoldTime,
        Func<TResult> onLongestHoldDuration,
        Func<TResult> onNumberOfHolds,
        Func<TResult> onAgentInteractionAndHoldDuration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OverallCustomerSentimentScore => onOverallCustomerSentimentScore(),
            _ when this == OverallAgentSentimentScore => onOverallAgentSentimentScore(),
            _ when this == CustomerSentimentScoreWithoutAgent => onCustomerSentimentScoreWithoutAgent(),
            _ when this == CustomerSentimentScoreWithAgent => onCustomerSentimentScoreWithAgent(),
            _ when this == NonTalkTime => onNonTalkTime(),
            _ when this == NonTalkTimePercentage => onNonTalkTimePercentage(),
            _ when this == NumberOfInterruptions => onNumberOfInterruptions(),
            _ when this == ContactDuration => onContactDuration(),
            _ when this == AgentInteractionDuration => onAgentInteractionDuration(),
            _ when this == CustomerHoldTime => onCustomerHoldTime(),
            _ when this == LongestHoldDuration => onLongestHoldDuration(),
            _ when this == NumberOfHolds => onNumberOfHolds(),
            _ when this == AgentInteractionAndHoldDuration => onAgentInteractionAndHoldDuration(),
            _ => otherwise(Value)
        };

    public void Match(Action onOverallCustomerSentimentScore,
        Action onOverallAgentSentimentScore,
        Action onCustomerSentimentScoreWithoutAgent,
        Action onCustomerSentimentScoreWithAgent,
        Action onNonTalkTime,
        Action onNonTalkTimePercentage,
        Action onNumberOfInterruptions,
        Action onContactDuration,
        Action onAgentInteractionDuration,
        Action onCustomerHoldTime,
        Action onLongestHoldDuration,
        Action onNumberOfHolds,
        Action onAgentInteractionAndHoldDuration,
        Action<string> otherwise)
    {
        if (this == OverallCustomerSentimentScore) onOverallCustomerSentimentScore();
        else if (this == OverallAgentSentimentScore) onOverallAgentSentimentScore();
        else if (this == CustomerSentimentScoreWithoutAgent) onCustomerSentimentScoreWithoutAgent();
        else if (this == CustomerSentimentScoreWithAgent) onCustomerSentimentScoreWithAgent();
        else if (this == NonTalkTime) onNonTalkTime();
        else if (this == NonTalkTimePercentage) onNonTalkTimePercentage();
        else if (this == NumberOfInterruptions) onNumberOfInterruptions();
        else if (this == ContactDuration) onContactDuration();
        else if (this == AgentInteractionDuration) onAgentInteractionDuration();
        else if (this == CustomerHoldTime) onCustomerHoldTime();
        else if (this == LongestHoldDuration) onLongestHoldDuration();
        else if (this == NumberOfHolds) onNumberOfHolds();
        else if (this == AgentInteractionAndHoldDuration) onAgentInteractionAndHoldDuration();
        else otherwise(Value);
    }
}
