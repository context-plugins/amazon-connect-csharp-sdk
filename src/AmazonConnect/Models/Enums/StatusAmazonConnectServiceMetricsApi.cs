using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The publish status of the metric. Valid values: PUBLISHED | SAVED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceMetricsApi>))]
public sealed class StatusAmazonConnectServiceMetricsApi : OpenStringEnum<StatusAmazonConnectServiceMetricsApi>
{
    private StatusAmazonConnectServiceMetricsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceMetricsApi Published = new("PUBLISHED");

    public static readonly StatusAmazonConnectServiceMetricsApi Saved = new("SAVED");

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
