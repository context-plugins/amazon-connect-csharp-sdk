using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// If the information failed to be extracted, one of the following failure codes occurs: QUOTA_EXCEEDED: The number of concurrent analytics jobs reached your service quota. INSUFFICIENT_CONVERSATION_CONTENT: Information extraction requires a conversation with at least one turn from each participant. FAILED_SAFETY_GUIDELINES: The extracted information cannot be provided because it failed to meet system safety guidelines. INTERNAL_ERROR: Internal system error. MAX_PACKAGE_FEATURE_ONLY: Information extraction is only available in Amazon Connect Customer instances.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureCodeRealTimeContactAnalysisSegmentExtractedInformation>))]
public sealed class FailureCodeRealTimeContactAnalysisSegmentExtractedInformation : OpenStringEnum<FailureCodeRealTimeContactAnalysisSegmentExtractedInformation>
{
    private FailureCodeRealTimeContactAnalysisSegmentExtractedInformation(string value) : base(value)
    {
    }

    public static readonly FailureCodeRealTimeContactAnalysisSegmentExtractedInformation QuotaExceeded = new(
        "QUOTA_EXCEEDED");

    public static readonly FailureCodeRealTimeContactAnalysisSegmentExtractedInformation InsufficientConversationContent = new(
        "INSUFFICIENT_CONVERSATION_CONTENT");

    public static readonly FailureCodeRealTimeContactAnalysisSegmentExtractedInformation FailedSafetyGuidelines = new(
        "FAILED_SAFETY_GUIDELINES");

    public static readonly FailureCodeRealTimeContactAnalysisSegmentExtractedInformation InternalError = new(
        "INTERNAL_ERROR");

    public static readonly FailureCodeRealTimeContactAnalysisSegmentExtractedInformation MaxPackageFeatureOnly = new(
        "MAX_PACKAGE_FEATURE_ONLY");

    public TResult Match<TResult>(Func<TResult> onQuotaExceeded,
        Func<TResult> onInsufficientConversationContent,
        Func<TResult> onFailedSafetyGuidelines,
        Func<TResult> onInternalError,
        Func<TResult> onMaxPackageFeatureOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == QuotaExceeded => onQuotaExceeded(),
            _ when this == InsufficientConversationContent => onInsufficientConversationContent(),
            _ when this == FailedSafetyGuidelines => onFailedSafetyGuidelines(),
            _ when this == InternalError => onInternalError(),
            _ when this == MaxPackageFeatureOnly => onMaxPackageFeatureOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onQuotaExceeded,
        Action onInsufficientConversationContent,
        Action onFailedSafetyGuidelines,
        Action onInternalError,
        Action onMaxPackageFeatureOnly,
        Action<string> otherwise)
    {
        if (this == QuotaExceeded) onQuotaExceeded();
        else if (this == InsufficientConversationContent) onInsufficientConversationContent();
        else if (this == FailedSafetyGuidelines) onFailedSafetyGuidelines();
        else if (this == InternalError) onInternalError();
        else if (this == MaxPackageFeatureOnly) onMaxPackageFeatureOnly();
        else otherwise(Value);
    }
}
