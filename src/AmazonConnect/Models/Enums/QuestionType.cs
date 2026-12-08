using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of the question.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QuestionType>))]
public sealed class QuestionType : OpenStringEnum<QuestionType>
{
    private QuestionType(string value) : base(value)
    {
    }

    public static readonly QuestionType Text = new("TEXT");

    public static readonly QuestionType Singleselect = new("SINGLESELECT");

    public static readonly QuestionType Numeric = new("NUMERIC");

    public static readonly QuestionType Multiselect = new("MULTISELECT");

    public static readonly QuestionType Datetime = new("DATETIME");

    public TResult Match<TResult>(Func<TResult> onText,
        Func<TResult> onSingleselect,
        Func<TResult> onNumeric,
        Func<TResult> onMultiselect,
        Func<TResult> onDatetime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Singleselect => onSingleselect(),
            _ when this == Numeric => onNumeric(),
            _ when this == Multiselect => onMultiselect(),
            _ when this == Datetime => onDatetime(),
            _ => otherwise(Value)
        };

    public void Match(Action onText,
        Action onSingleselect,
        Action onNumeric,
        Action onMultiselect,
        Action onDatetime,
        Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Singleselect) onSingleselect();
        else if (this == Numeric) onNumeric();
        else if (this == Multiselect) onMultiselect();
        else if (this == Datetime) onDatetime();
        else otherwise(Value);
    }
}
