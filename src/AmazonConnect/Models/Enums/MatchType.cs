using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The match type combining search criteria using multiple search texts in a transcript criteria.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MatchType>))]
public sealed class MatchType : OpenStringEnum<MatchType>
{
    private MatchType(string value) : base(value)
    {
    }

    public static readonly MatchType MatchAll = new("MATCH_ALL");

    public static readonly MatchType MatchAny = new("MATCH_ANY");

    public static readonly MatchType MatchExact = new("MATCH_EXACT");

    public static readonly MatchType MatchNone = new("MATCH_NONE");

    public TResult Match<TResult>(Func<TResult> onMatchAll,
        Func<TResult> onMatchAny,
        Func<TResult> onMatchExact,
        Func<TResult> onMatchNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MatchAll => onMatchAll(),
            _ when this == MatchAny => onMatchAny(),
            _ when this == MatchExact => onMatchExact(),
            _ when this == MatchNone => onMatchNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onMatchAll,
        Action onMatchAny,
        Action onMatchExact,
        Action onMatchNone,
        Action<string> otherwise)
    {
        if (this == MatchAll) onMatchAll();
        else if (this == MatchAny) onMatchAny();
        else if (this == MatchExact) onMatchExact();
        else if (this == MatchNone) onMatchNone();
        else otherwise(Value);
    }
}
