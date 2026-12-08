using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The segment type. Classic : Segments created using traditional SegmentGroup structure Enhanced : Segments created using SQL queries
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SegmentTypeAmazonConnectServiceSegmentDefinitionsApi>))]
public sealed class SegmentTypeAmazonConnectServiceSegmentDefinitionsApi : OpenStringEnum<SegmentTypeAmazonConnectServiceSegmentDefinitionsApi>
{
    private SegmentTypeAmazonConnectServiceSegmentDefinitionsApi(string value) : base(value)
    {
    }

    public static readonly SegmentTypeAmazonConnectServiceSegmentDefinitionsApi Classic = new("CLASSIC");

    public static readonly SegmentTypeAmazonConnectServiceSegmentDefinitionsApi Enhanced = new("ENHANCED");

    public TResult Match<TResult>(Func<TResult> onClassic, Func<TResult> onEnhanced, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Classic => onClassic(),
            _ when this == Enhanced => onEnhanced(),
            _ => otherwise(Value)
        };

    public void Match(Action onClassic, Action onEnhanced, Action<string> otherwise)
    {
        if (this == Classic) onClassic();
        else if (this == Enhanced) onEnhanced();
        else otherwise(Value);
    }
}
