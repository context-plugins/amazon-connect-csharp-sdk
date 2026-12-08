using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The data type of the sort attribute (e.g., string, number, date).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataTypeEnum>))]
public sealed class DataTypeEnum : OpenStringEnum<DataTypeEnum>
{
    private DataTypeEnum(string value) : base(value)
    {
    }

    public static readonly DataTypeEnum String = new("STRING");

    public static readonly DataTypeEnum Number = new("NUMBER");

    public static readonly DataTypeEnum Date = new("DATE");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onNumber,
        Func<TResult> onDate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Number => onNumber(),
            _ when this == Date => onDate(),
            _ => otherwise(Value)
        };

    public void Match(Action onString, Action onNumber, Action onDate, Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Number) onNumber();
        else if (this == Date) onDate();
        else otherwise(Value);
    }
}
