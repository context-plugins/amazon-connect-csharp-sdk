using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// An automation condition for a Contact Lens category.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Condition>))]
public sealed class Condition : OpenStringEnum<Condition>
{
    private Condition(string value) : base(value)
    {
    }

    public static readonly Condition Present = new("PRESENT");

    public static readonly Condition NotPresent = new("NOT_PRESENT");

    public TResult Match<TResult>(Func<TResult> onPresent,
        Func<TResult> onNotPresent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Present => onPresent(),
            _ when this == NotPresent => onNotPresent(),
            _ => otherwise(Value)
        };

    public void Match(Action onPresent, Action onNotPresent, Action<string> otherwise)
    {
        if (this == Present) onPresent();
        else if (this == NotPresent) onNotPresent();
        else otherwise(Value);
    }
}
