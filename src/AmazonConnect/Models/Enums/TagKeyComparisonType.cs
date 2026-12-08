using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of comparison to be made when evaluating the tag key in tag search condition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TagKeyComparisonType>))]
public sealed class TagKeyComparisonType : OpenStringEnum<TagKeyComparisonType>
{
    private TagKeyComparisonType(string value) : base(value)
    {
    }

    public static readonly TagKeyComparisonType StartsWith = new("STARTS_WITH");

    public static readonly TagKeyComparisonType Contains = new("CONTAINS");

    public static readonly TagKeyComparisonType Exact = new("EXACT");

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
