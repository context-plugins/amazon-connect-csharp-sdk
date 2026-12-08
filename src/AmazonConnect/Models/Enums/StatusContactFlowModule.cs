using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the flow module.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusContactFlowModule>))]
public sealed class StatusContactFlowModule : OpenStringEnum<StatusContactFlowModule>
{
    private StatusContactFlowModule(string value) : base(value)
    {
    }

    public static readonly StatusContactFlowModule Published = new("PUBLISHED");

    public static readonly StatusContactFlowModule Saved = new("SAVED");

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
