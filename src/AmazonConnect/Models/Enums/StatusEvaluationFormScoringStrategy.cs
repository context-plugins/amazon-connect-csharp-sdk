using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The scoring status of the evaluation form.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEvaluationFormScoringStrategy>))]
public sealed class StatusEvaluationFormScoringStrategy : OpenStringEnum<StatusEvaluationFormScoringStrategy>
{
    private StatusEvaluationFormScoringStrategy(string value) : base(value)
    {
    }

    public static readonly StatusEvaluationFormScoringStrategy Enabled = new("ENABLED");

    public static readonly StatusEvaluationFormScoringStrategy Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
