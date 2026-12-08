using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Defines how to interact with the source data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTypeAmazonConnectServiceOperationsApi>))]
public sealed class SourceTypeAmazonConnectServiceOperationsApi : OpenStringEnum<SourceTypeAmazonConnectServiceOperationsApi>
{
    private SourceTypeAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly SourceTypeAmazonConnectServiceOperationsApi All = new("ALL");

    public static readonly SourceTypeAmazonConnectServiceOperationsApi Any = new("ANY");

    public static readonly SourceTypeAmazonConnectServiceOperationsApi None = new("NONE");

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
