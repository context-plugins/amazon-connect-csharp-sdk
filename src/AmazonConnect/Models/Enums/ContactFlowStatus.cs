using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the flow.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContactFlowStatus>))]
public sealed class ContactFlowStatus : OpenStringEnum<ContactFlowStatus>
{
    private ContactFlowStatus(string value) : base(value)
    {
    }

    public static readonly ContactFlowStatus Published = new("PUBLISHED");

    public static readonly ContactFlowStatus Saved = new("SAVED");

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
