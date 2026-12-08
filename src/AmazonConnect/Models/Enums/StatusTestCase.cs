using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Indicates the test status as either SAVED or PUBLISHED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTestCase>))]
public sealed class StatusTestCase : OpenStringEnum<StatusTestCase>
{
    private StatusTestCase(string value) : base(value)
    {
    }

    public static readonly StatusTestCase Published = new("PUBLISHED");

    public static readonly StatusTestCase Saved = new("SAVED");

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
