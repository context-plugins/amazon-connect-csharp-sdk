using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The summary's value type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueTypeDataTableValueSummary>))]
public sealed class ValueTypeDataTableValueSummary : OpenStringEnum<ValueTypeDataTableValueSummary>
{
    private ValueTypeDataTableValueSummary(string value) : base(value)
    {
    }

    public static readonly ValueTypeDataTableValueSummary Text = new("TEXT");

    public static readonly ValueTypeDataTableValueSummary Number = new("NUMBER");

    public static readonly ValueTypeDataTableValueSummary Boolean = new("BOOLEAN");

    public static readonly ValueTypeDataTableValueSummary TextList = new("TEXT_LIST");

    public static readonly ValueTypeDataTableValueSummary NumberList = new("NUMBER_LIST");

    public TResult Match<TResult>(Func<TResult> onText,
        Func<TResult> onNumber,
        Func<TResult> onBoolean,
        Func<TResult> onTextList,
        Func<TResult> onNumberList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Number => onNumber(),
            _ when this == Boolean => onBoolean(),
            _ when this == TextList => onTextList(),
            _ when this == NumberList => onNumberList(),
            _ => otherwise(Value)
        };

    public void Match(Action onText,
        Action onNumber,
        Action onBoolean,
        Action onTextList,
        Action onNumberList,
        Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Number) onNumber();
        else if (this == Boolean) onBoolean();
        else if (this == TextList) onTextList();
        else if (this == NumberList) onNumberList();
        else otherwise(Value);
    }
}
