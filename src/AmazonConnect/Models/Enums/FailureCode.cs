using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// If the summary failed to be generated, one of the following failure codes occurs: QUOTA_EXCEEDED: The number of concurrent analytics jobs reached your service quota. INSUFFICIENT_CONVERSATION_CONTENT: The conversation needs to have at least one turn from both the participants in order to generate the summary. FAILED_SAFETY_GUIDELINES: The generated summary cannot be provided because it failed to meet system safety guidelines. INVALID_ANALYSIS_CONFIGURATION: This code occurs when, for example, you're using a language that isn't supported by generative AI-powered post-contact summaries. INTERNAL
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureCode>))]
public sealed class FailureCode : OpenStringEnum<FailureCode>
{
    private FailureCode(string value) : base(value)
    {
    }

    public static readonly FailureCode QuotaExceeded = new("QUOTA_EXCEEDED");

    public static readonly FailureCode InsufficientConversationContent = new("INSUFFICIENT_CONVERSATION_CONTENT");

    public static readonly FailureCode FailedSafetyGuidelines = new("FAILED_SAFETY_GUIDELINES");

    public static readonly FailureCode InvalidAnalysisConfiguration = new("INVALID_ANALYSIS_CONFIGURATION");

    public static readonly FailureCode InternalError = new("INTERNAL_ERROR");

    public TResult Match<TResult>(Func<TResult> onQuotaExceeded,
        Func<TResult> onInsufficientConversationContent,
        Func<TResult> onFailedSafetyGuidelines,
        Func<TResult> onInvalidAnalysisConfiguration,
        Func<TResult> onInternalError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == QuotaExceeded => onQuotaExceeded(),
            _ when this == InsufficientConversationContent => onInsufficientConversationContent(),
            _ when this == FailedSafetyGuidelines => onFailedSafetyGuidelines(),
            _ when this == InvalidAnalysisConfiguration => onInvalidAnalysisConfiguration(),
            _ when this == InternalError => onInternalError(),
            _ => otherwise(Value)
        };

    public void Match(Action onQuotaExceeded,
        Action onInsufficientConversationContent,
        Action onFailedSafetyGuidelines,
        Action onInvalidAnalysisConfiguration,
        Action onInternalError,
        Action<string> otherwise)
    {
        if (this == QuotaExceeded) onQuotaExceeded();
        else if (this == InsufficientConversationContent) onInsufficientConversationContent();
        else if (this == FailedSafetyGuidelines) onFailedSafetyGuidelines();
        else if (this == InvalidAnalysisConfiguration) onInvalidAnalysisConfiguration();
        else if (this == InternalError) onInternalError();
        else otherwise(Value);
    }
}
