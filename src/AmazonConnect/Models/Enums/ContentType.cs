using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The content type of the field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContentType>))]
public sealed class ContentType : OpenStringEnum<ContentType>
{
    private ContentType(string value) : base(value)
    {
    }

    public static readonly ContentType String = new("STRING");

    public static readonly ContentType Number = new("NUMBER");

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
