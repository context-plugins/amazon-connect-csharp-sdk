using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the flow.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceContactFlowsApi>))]
public sealed class StatusAmazonConnectServiceContactFlowsApi : OpenStringEnum<StatusAmazonConnectServiceContactFlowsApi>
{
    private StatusAmazonConnectServiceContactFlowsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceContactFlowsApi Published = new("PUBLISHED");

    public static readonly StatusAmazonConnectServiceContactFlowsApi Saved = new("SAVED");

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
