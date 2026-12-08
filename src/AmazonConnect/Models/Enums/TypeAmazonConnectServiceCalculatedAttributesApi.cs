using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of logical relationship between the dimensions of the Filter group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonConnectServiceCalculatedAttributesApi>))]
public sealed class TypeAmazonConnectServiceCalculatedAttributesApi : OpenStringEnum<TypeAmazonConnectServiceCalculatedAttributesApi>
{
    private TypeAmazonConnectServiceCalculatedAttributesApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonConnectServiceCalculatedAttributesApi All = new("ALL");

    public static readonly TypeAmazonConnectServiceCalculatedAttributesApi Any = new("ANY");

    public static readonly TypeAmazonConnectServiceCalculatedAttributesApi None = new("NONE");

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
