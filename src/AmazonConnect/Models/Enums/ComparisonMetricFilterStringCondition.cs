using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The comparison operator. Valid values: MATCHES_ANY (matches any of the specified values) | MATCHES_NONE (matches none of the specified values).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonMetricFilterStringCondition>))]
public sealed class ComparisonMetricFilterStringCondition : OpenStringEnum<ComparisonMetricFilterStringCondition>
{
    private ComparisonMetricFilterStringCondition(string value) : base(value)
    {
    }

    public static readonly ComparisonMetricFilterStringCondition MatchesAny = new("MATCHES_ANY");

    public static readonly ComparisonMetricFilterStringCondition MatchesNone = new("MATCHES_NONE");

    public TResult Match<TResult>(Func<TResult> onMatchesAny,
        Func<TResult> onMatchesNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MatchesAny => onMatchesAny(),
            _ when this == MatchesNone => onMatchesNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onMatchesAny, Action onMatchesNone, Action<string> otherwise)
    {
        if (this == MatchesAny) onMatchesAny();
        else if (this == MatchesNone) onMatchesNone();
        else otherwise(Value);
    }
}
