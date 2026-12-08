using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The string condition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonFilterV2StringCondition>))]
public sealed class ComparisonFilterV2StringCondition : OpenStringEnum<ComparisonFilterV2StringCondition>
{
    private ComparisonFilterV2StringCondition(string value) : base(value)
    {
    }

    public static readonly ComparisonFilterV2StringCondition NotExists = new("NOT_EXISTS");

    public TResult Match<TResult>(Func<TResult> onNotExists, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotExists => onNotExists(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotExists, Action<string> otherwise)
    {
        if (this == NotExists) onNotExists();
        else otherwise(Value);
    }
}
