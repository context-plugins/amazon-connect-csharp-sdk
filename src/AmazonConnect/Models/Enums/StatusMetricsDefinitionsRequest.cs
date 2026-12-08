using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The publish status of the metric. Set to PUBLISHED to make the metric available for use in dashboards and reports, or SAVED to keep it in draft state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusMetricsDefinitionsRequest>))]
public sealed class StatusMetricsDefinitionsRequest : OpenStringEnum<StatusMetricsDefinitionsRequest>
{
    private StatusMetricsDefinitionsRequest(string value) : base(value)
    {
    }

    public static readonly StatusMetricsDefinitionsRequest Published = new("PUBLISHED");

    public static readonly StatusMetricsDefinitionsRequest Saved = new("SAVED");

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
