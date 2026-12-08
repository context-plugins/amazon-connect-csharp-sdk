using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The current status of the validation process. Valid values: IN_PROGRESS, COMPLETED, FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetEvaluationFormValidationResponse>))]
public sealed class StatusGetEvaluationFormValidationResponse : OpenStringEnum<StatusGetEvaluationFormValidationResponse>
{
    private StatusGetEvaluationFormValidationResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetEvaluationFormValidationResponse InProgress = new("IN_PROGRESS");

    public static readonly StatusGetEvaluationFormValidationResponse Completed = new("COMPLETED");

    public static readonly StatusGetEvaluationFormValidationResponse Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
