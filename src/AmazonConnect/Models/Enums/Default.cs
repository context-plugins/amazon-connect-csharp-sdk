using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The default font family to use in the workspace theme.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Default>))]
public sealed class Default : OpenStringEnum<Default>
{
    private Default(string value) : base(value)
    {
    }

    public static readonly Default Arial = new("Arial");

    public static readonly Default CourierNew = new("Courier New");

    public static readonly Default Georgia = new("Georgia");

    public static readonly Default TimesNewRoman = new("Times New Roman");

    public static readonly Default Trebuchet = new("Trebuchet");

    public static readonly Default Verdana = new("Verdana");

    public TResult Match<TResult>(Func<TResult> onArial,
        Func<TResult> onCourierNew,
        Func<TResult> onGeorgia,
        Func<TResult> onTimesNewRoman,
        Func<TResult> onTrebuchet,
        Func<TResult> onVerdana,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Arial => onArial(),
            _ when this == CourierNew => onCourierNew(),
            _ when this == Georgia => onGeorgia(),
            _ when this == TimesNewRoman => onTimesNewRoman(),
            _ when this == Trebuchet => onTrebuchet(),
            _ when this == Verdana => onVerdana(),
            _ => otherwise(Value)
        };

    public void Match(Action onArial,
        Action onCourierNew,
        Action onGeorgia,
        Action onTimesNewRoman,
        Action onTrebuchet,
        Action onVerdana,
        Action<string> otherwise)
    {
        if (this == Arial) onArial();
        else if (this == CourierNew) onCourierNew();
        else if (this == Georgia) onGeorgia();
        else if (this == TimesNewRoman) onTimesNewRoman();
        else if (this == Trebuchet) onTrebuchet();
        else if (this == Verdana) onVerdana();
        else otherwise(Value);
    }
}
