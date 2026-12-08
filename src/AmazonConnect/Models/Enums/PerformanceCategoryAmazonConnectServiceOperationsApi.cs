using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The performance category for the evaluation score.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PerformanceCategoryAmazonConnectServiceOperationsApi>))]
public sealed class PerformanceCategoryAmazonConnectServiceOperationsApi : OpenStringEnum<PerformanceCategoryAmazonConnectServiceOperationsApi>
{
    private PerformanceCategoryAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly PerformanceCategoryAmazonConnectServiceOperationsApi NeedsImprovement = new(
        "NEEDS_IMPROVEMENT");

    public static readonly PerformanceCategoryAmazonConnectServiceOperationsApi ExceedsExpectations = new(
        "EXCEEDS_EXPECTATIONS");

    public TResult Match<TResult>(Func<TResult> onNeedsImprovement,
        Func<TResult> onExceedsExpectations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NeedsImprovement => onNeedsImprovement(),
            _ when this == ExceedsExpectations => onExceedsExpectations(),
            _ => otherwise(Value)
        };

    public void Match(Action onNeedsImprovement, Action onExceedsExpectations, Action<string> otherwise)
    {
        if (this == NeedsImprovement) onNeedsImprovement();
        else if (this == ExceedsExpectations) onExceedsExpectations();
        else otherwise(Value);
    }
}
