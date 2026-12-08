using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Define whether to include or exclude the profiles that fit the segment criteria.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IncludeAmazonConnectServiceOperationsApi>))]
public sealed class IncludeAmazonConnectServiceOperationsApi : OpenStringEnum<IncludeAmazonConnectServiceOperationsApi>
{
    private IncludeAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly IncludeAmazonConnectServiceOperationsApi All = new("ALL");

    public static readonly IncludeAmazonConnectServiceOperationsApi Any = new("ANY");

    public static readonly IncludeAmazonConnectServiceOperationsApi None = new("NONE");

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
