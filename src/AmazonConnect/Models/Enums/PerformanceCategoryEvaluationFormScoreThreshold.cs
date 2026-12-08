using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The performance category name.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PerformanceCategoryEvaluationFormScoreThreshold>))]
public sealed class PerformanceCategoryEvaluationFormScoreThreshold : OpenStringEnum<PerformanceCategoryEvaluationFormScoreThreshold>
{
    private PerformanceCategoryEvaluationFormScoreThreshold(string value) : base(value)
    {
    }

    public static readonly PerformanceCategoryEvaluationFormScoreThreshold NeedsImprovement = new("NEEDS_IMPROVEMENT");

    public static readonly PerformanceCategoryEvaluationFormScoreThreshold ExceedsExpectations = new(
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
