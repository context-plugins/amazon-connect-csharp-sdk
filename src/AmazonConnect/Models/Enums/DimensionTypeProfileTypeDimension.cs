using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The action to segment on.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DimensionTypeProfileTypeDimension>))]
public sealed class DimensionTypeProfileTypeDimension : OpenStringEnum<DimensionTypeProfileTypeDimension>
{
    private DimensionTypeProfileTypeDimension(string value) : base(value)
    {
    }

    public static readonly DimensionTypeProfileTypeDimension Inclusive = new("INCLUSIVE");

    public static readonly DimensionTypeProfileTypeDimension Exclusive = new("EXCLUSIVE");

    public TResult Match<TResult>(Func<TResult> onInclusive,
        Func<TResult> onExclusive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inclusive => onInclusive(),
            _ when this == Exclusive => onExclusive(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclusive, Action onExclusive, Action<string> otherwise)
    {
        if (this == Inclusive) onInclusive();
        else if (this == Exclusive) onExclusive();
        else otherwise(Value);
    }
}
