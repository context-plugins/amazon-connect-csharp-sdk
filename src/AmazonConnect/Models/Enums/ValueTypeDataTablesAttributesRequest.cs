using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of value allowed or the resultant type after the value's expression is evaluated. Must be one of TEXT, TEXT_LIST, NUMBER, NUMBER_LIST, and BOOLEAN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueTypeDataTablesAttributesRequest>))]
public sealed class ValueTypeDataTablesAttributesRequest : OpenStringEnum<ValueTypeDataTablesAttributesRequest>
{
    private ValueTypeDataTablesAttributesRequest(string value) : base(value)
    {
    }

    public static readonly ValueTypeDataTablesAttributesRequest Text = new("TEXT");

    public static readonly ValueTypeDataTablesAttributesRequest Number = new("NUMBER");

    public static readonly ValueTypeDataTablesAttributesRequest Boolean = new("BOOLEAN");

    public static readonly ValueTypeDataTablesAttributesRequest TextList = new("TEXT_LIST");

    public static readonly ValueTypeDataTablesAttributesRequest NumberList = new("NUMBER_LIST");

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
