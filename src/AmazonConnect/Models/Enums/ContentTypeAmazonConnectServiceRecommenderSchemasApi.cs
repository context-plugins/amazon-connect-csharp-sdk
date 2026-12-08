using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The data type of the column value. Valid values are String and Number. The default value is String.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContentTypeAmazonConnectServiceRecommenderSchemasApi>))]
public sealed class ContentTypeAmazonConnectServiceRecommenderSchemasApi : OpenStringEnum<ContentTypeAmazonConnectServiceRecommenderSchemasApi>
{
    private ContentTypeAmazonConnectServiceRecommenderSchemasApi(string value) : base(value)
    {
    }

    public static readonly ContentTypeAmazonConnectServiceRecommenderSchemasApi String = new("STRING");

    public static readonly ContentTypeAmazonConnectServiceRecommenderSchemasApi Number = new("NUMBER");

    public TResult Match<TResult>(Func<TResult> onString, Func<TResult> onNumber, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Number => onNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onString, Action onNumber, Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Number) onNumber();
        else otherwise(Value);
    }
}
