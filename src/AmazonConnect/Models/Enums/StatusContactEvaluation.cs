using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the evaluation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusContactEvaluation>))]
public sealed class StatusContactEvaluation : OpenStringEnum<StatusContactEvaluation>
{
    private StatusContactEvaluation(string value) : base(value)
    {
    }

    public static readonly StatusContactEvaluation Complete = new("COMPLETE");

    public static readonly StatusContactEvaluation InProgress = new("IN_PROGRESS");

    public static readonly StatusContactEvaluation Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onComplete,
        Func<TResult> onInProgress,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complete => onComplete(),
            _ when this == InProgress => onInProgress(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplete, Action onInProgress, Action onDeleted, Action<string> otherwise)
    {
        if (this == Complete) onComplete();
        else if (this == InProgress) onInProgress();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
