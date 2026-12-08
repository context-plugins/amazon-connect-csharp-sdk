using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of comparison. Only "less than" (LT) comparisons are supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonThreshold>))]
public sealed class ComparisonThreshold : OpenStringEnum<ComparisonThreshold>
{
    private ComparisonThreshold(string value) : base(value)
    {
    }

    public static readonly ComparisonThreshold Lt = new("LT");

    public TResult Match<TResult>(Func<TResult> onLt, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lt => onLt(),
            _ => otherwise(Value)
        };

    public void Match(Action onLt, Action<string> otherwise)
    {
        if (this == Lt) onLt();
        else otherwise(Value);
    }
}
