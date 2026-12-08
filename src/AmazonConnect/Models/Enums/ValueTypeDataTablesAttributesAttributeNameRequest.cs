using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The updated value type for the attribute. When changing value types, existing values are not deleted but may return default values if incompatible.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueTypeDataTablesAttributesAttributeNameRequest>))]
public sealed class ValueTypeDataTablesAttributesAttributeNameRequest : OpenStringEnum<ValueTypeDataTablesAttributesAttributeNameRequest>
{
    private ValueTypeDataTablesAttributesAttributeNameRequest(string value) : base(value)
    {
    }

    public static readonly ValueTypeDataTablesAttributesAttributeNameRequest Text = new("TEXT");

    public static readonly ValueTypeDataTablesAttributesAttributeNameRequest Number = new("NUMBER");

    public static readonly ValueTypeDataTablesAttributesAttributeNameRequest Boolean = new("BOOLEAN");

    public static readonly ValueTypeDataTablesAttributesAttributeNameRequest TextList = new("TEXT_LIST");

    public static readonly ValueTypeDataTablesAttributesAttributeNameRequest NumberList = new("NUMBER_LIST");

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
