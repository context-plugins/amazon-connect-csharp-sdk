using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the evaluation form.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEvaluationFormVersionSummary>))]
public sealed class StatusEvaluationFormVersionSummary : OpenStringEnum<StatusEvaluationFormVersionSummary>
{
    private StatusEvaluationFormVersionSummary(string value) : base(value)
    {
    }

    public static readonly StatusEvaluationFormVersionSummary Draft = new("DRAFT");

    public static readonly StatusEvaluationFormVersionSummary Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onDraft, Func<TResult> onActive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft, Action onActive, Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
