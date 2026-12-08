using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The publish status of the metric. Valid values: PUBLISHED | SAVED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusMetricDefinition>))]
public sealed class StatusMetricDefinition : OpenStringEnum<StatusMetricDefinition>
{
    private StatusMetricDefinition(string value) : base(value)
    {
    }

    public static readonly StatusMetricDefinition Published = new("PUBLISHED");

    public static readonly StatusMetricDefinition Saved = new("SAVED");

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
