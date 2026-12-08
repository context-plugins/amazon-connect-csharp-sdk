using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// A condition that filters views by their status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ViewStatusCondition>))]
public sealed class ViewStatusCondition : OpenStringEnum<ViewStatusCondition>
{
    private ViewStatusCondition(string value) : base(value)
    {
    }

    public static readonly ViewStatusCondition Published = new("PUBLISHED");

    public static readonly ViewStatusCondition Saved = new("SAVED");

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
