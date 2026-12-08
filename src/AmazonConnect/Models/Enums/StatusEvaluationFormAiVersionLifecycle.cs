using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the AI version. Valid values: Latest - The most recent AI version. Preview - An AI version available for preview. Active - An AI version that is currently available. Deprecated - An AI version that is no longer recommended for use. Removed - An AI version that is no longer available.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEvaluationFormAiVersionLifecycle>))]
public sealed class StatusEvaluationFormAiVersionLifecycle : OpenStringEnum<StatusEvaluationFormAiVersionLifecycle>
{
    private StatusEvaluationFormAiVersionLifecycle(string value) : base(value)
    {
    }

    public static readonly StatusEvaluationFormAiVersionLifecycle Latest = new("LATEST");

    public static readonly StatusEvaluationFormAiVersionLifecycle Preview = new("PREVIEW");

    public static readonly StatusEvaluationFormAiVersionLifecycle Active = new("ACTIVE");

    public static readonly StatusEvaluationFormAiVersionLifecycle Deprecated = new("DEPRECATED");

    public TResult Match<TResult>(Func<TResult> onLatest,
        Func<TResult> onPreview,
        Func<TResult> onActive,
        Func<TResult> onDeprecated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Latest => onLatest(),
            _ when this == Preview => onPreview(),
            _ when this == Active => onActive(),
            _ when this == Deprecated => onDeprecated(),
            _ => otherwise(Value)
        };

    public void Match(Action onLatest, Action onPreview, Action onActive, Action onDeprecated, Action<string> otherwise)
    {
        if (this == Latest) onLatest();
        else if (this == Preview) onPreview();
        else if (this == Active) onActive();
        else if (this == Deprecated) onDeprecated();
        else otherwise(Value);
    }
}
