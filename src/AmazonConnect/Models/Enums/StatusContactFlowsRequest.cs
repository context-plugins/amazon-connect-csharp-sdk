using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Indicates the flow status as either SAVED or PUBLISHED. The PUBLISHED status will initiate validation on the content. the SAVED status does not initiate validation of the content. SAVED | PUBLISHED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusContactFlowsRequest>))]
public sealed class StatusContactFlowsRequest : OpenStringEnum<StatusContactFlowsRequest>
{
    private StatusContactFlowsRequest(string value) : base(value)
    {
    }

    public static readonly StatusContactFlowsRequest Published = new("PUBLISHED");

    public static readonly StatusContactFlowsRequest Saved = new("SAVED");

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
