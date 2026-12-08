using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The publish status of the metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusMetricSummary>))]
public sealed class StatusMetricSummary : OpenStringEnum<StatusMetricSummary>
{
    private StatusMetricSummary(string value) : base(value)
    {
    }

    public static readonly StatusMetricSummary Published = new("PUBLISHED");

    public static readonly StatusMetricSummary Saved = new("SAVED");

    public TResult Match<TResult>(Func<TResult> onPublished, Func<TResult> onSaved, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Published => onPublished(),
            _ when this == Saved => onSaved(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublished, Action onSaved, Action<string> otherwise)
    {
        if (this == Published) onPublished();
        else if (this == Saved) onSaved();
        else otherwise(Value);
    }
}
