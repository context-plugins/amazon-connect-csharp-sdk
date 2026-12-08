using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// A comparator to be used against list of values.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Comparator>))]
public sealed class Comparator : OpenStringEnum<Comparator>
{
    private Comparator(string value) : base(value)
    {
    }

    public static readonly Comparator In = new("IN");

    public static readonly Comparator NotIn = new("NOT_IN");

    public static readonly Comparator AllIn = new("ALL_IN");

    public static readonly Comparator Exact = new("EXACT");

    public TResult Match<TResult>(Func<TResult> onIn,
        Func<TResult> onNotIn,
        Func<TResult> onAllIn,
        Func<TResult> onExact,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == In => onIn(),
            _ when this == NotIn => onNotIn(),
            _ when this == AllIn => onAllIn(),
            _ when this == Exact => onExact(),
            _ => otherwise(Value)
        };

    public void Match(Action onIn, Action onNotIn, Action onAllIn, Action onExact, Action<string> otherwise)
    {
        if (this == In) onIn();
        else if (this == NotIn) onNotIn();
        else if (this == AllIn) onAllIn();
        else if (this == Exact) onExact();
        else otherwise(Value);
    }
}
