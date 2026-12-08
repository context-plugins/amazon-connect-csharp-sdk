using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The sort order for the attribute (ascending or descending).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderAmazonConnectServiceSegmentDefinitionsApi>))]
public sealed class OrderAmazonConnectServiceSegmentDefinitionsApi : OpenStringEnum<OrderAmazonConnectServiceSegmentDefinitionsApi>
{
    private OrderAmazonConnectServiceSegmentDefinitionsApi(string value) : base(value)
    {
    }

    public static readonly OrderAmazonConnectServiceSegmentDefinitionsApi Asc = new("ASC");

    public static readonly OrderAmazonConnectServiceSegmentDefinitionsApi Desc = new("DESC");

    public TResult Match<TResult>(Func<TResult> onAsc, Func<TResult> onDesc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asc => onAsc(),
            _ when this == Desc => onDesc(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsc, Action onDesc, Action<string> otherwise)
    {
        if (this == Asc) onAsc();
        else if (this == Desc) onDesc();
        else otherwise(Value);
    }
}
