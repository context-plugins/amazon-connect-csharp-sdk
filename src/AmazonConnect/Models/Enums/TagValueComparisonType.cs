using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of comparison to be made when evaluating the tag value in tag search condition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TagValueComparisonType>))]
public sealed class TagValueComparisonType : OpenStringEnum<TagValueComparisonType>
{
    private TagValueComparisonType(string value) : base(value)
    {
    }

    public static readonly TagValueComparisonType StartsWith = new("STARTS_WITH");

    public static readonly TagValueComparisonType Contains = new("CONTAINS");

    public static readonly TagValueComparisonType Exact = new("EXACT");

    public TResult Match<TResult>(Func<TResult> onStartsWith,
        Func<TResult> onContains,
        Func<TResult> onExact,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StartsWith => onStartsWith(),
            _ when this == Contains => onContains(),
            _ when this == Exact => onExact(),
            _ => otherwise(Value)
        };

    public void Match(Action onStartsWith, Action onContains, Action onExact, Action<string> otherwise)
    {
        if (this == StartsWith) onStartsWith();
        else if (this == Contains) onContains();
        else if (this == Exact) onExact();
        else otherwise(Value);
    }
}
