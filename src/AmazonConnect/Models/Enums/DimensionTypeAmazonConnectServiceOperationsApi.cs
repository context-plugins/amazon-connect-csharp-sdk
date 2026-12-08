using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The action to segment on.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DimensionTypeAmazonConnectServiceOperationsApi>))]
public sealed class DimensionTypeAmazonConnectServiceOperationsApi : OpenStringEnum<DimensionTypeAmazonConnectServiceOperationsApi>
{
    private DimensionTypeAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly DimensionTypeAmazonConnectServiceOperationsApi Inclusive = new("INCLUSIVE");

    public static readonly DimensionTypeAmazonConnectServiceOperationsApi Exclusive = new("EXCLUSIVE");

    public static readonly DimensionTypeAmazonConnectServiceOperationsApi Contains = new("CONTAINS");

    public static readonly DimensionTypeAmazonConnectServiceOperationsApi BeginsWith = new("BEGINS_WITH");

    public static readonly DimensionTypeAmazonConnectServiceOperationsApi EndsWith = new("ENDS_WITH");

    public TResult Match<TResult>(Func<TResult> onInclusive,
        Func<TResult> onExclusive,
        Func<TResult> onContains,
        Func<TResult> onBeginsWith,
        Func<TResult> onEndsWith,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inclusive => onInclusive(),
            _ when this == Exclusive => onExclusive(),
            _ when this == Contains => onContains(),
            _ when this == BeginsWith => onBeginsWith(),
            _ when this == EndsWith => onEndsWith(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclusive,
        Action onExclusive,
        Action onContains,
        Action onBeginsWith,
        Action onEndsWith,
        Action<string> otherwise)
    {
        if (this == Inclusive) onInclusive();
        else if (this == Exclusive) onExclusive();
        else if (this == Contains) onContains();
        else if (this == BeginsWith) onBeginsWith();
        else if (this == EndsWith) onEndsWith();
        else otherwise(Value);
    }
}
