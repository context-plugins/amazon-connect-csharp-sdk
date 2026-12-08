using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Define whether to include or exclude objects for Calculated Attributed calculation that fit the filter groups criteria.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Include>))]
public sealed class Include : OpenStringEnum<Include>
{
    private Include(string value) : base(value)
    {
    }

    public static readonly Include All = new("ALL");

    public static readonly Include Any = new("ANY");

    public static readonly Include None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onAny,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Any => onAny(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onAny, Action onNone, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Any) onAny();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
