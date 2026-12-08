using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The display mode of the single select question.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DisplayAs>))]
public sealed class DisplayAs : OpenStringEnum<DisplayAs>
{
    private DisplayAs(string value) : base(value)
    {
    }

    public static readonly DisplayAs Dropdown = new("DROPDOWN");

    public static readonly DisplayAs Radio = new("RADIO");

    public TResult Match<TResult>(Func<TResult> onDropdown, Func<TResult> onRadio, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Dropdown => onDropdown(),
            _ when this == Radio => onRadio(),
            _ => otherwise(Value)
        };

    public void Match(Action onDropdown, Action onRadio, Action<string> otherwise)
    {
        if (this == Dropdown) onDropdown();
        else if (this == Radio) onRadio();
        else otherwise(Value);
    }
}
