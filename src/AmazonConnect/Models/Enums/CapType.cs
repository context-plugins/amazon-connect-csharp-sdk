using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of diversity cap to apply. Valid values are PERCENTAGE (interpret Target as a percentage of returned items) and VALUE (interpret Target as an absolute count).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapType>))]
public sealed class CapType : OpenStringEnum<CapType>
{
    private CapType(string value) : base(value)
    {
    }

    public static readonly CapType Percentage = new("PERCENTAGE");

    public static readonly CapType ValueMember = new("VALUE");

    public TResult Match<TResult>(Func<TResult> onPercentage,
        Func<TResult> onValueMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Percentage => onPercentage(),
            _ when this == ValueMember => onValueMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onPercentage, Action onValueMember, Action<string> otherwise)
    {
        if (this == Percentage) onPercentage();
        else if (this == ValueMember) onValueMember();
        else otherwise(Value);
    }
}
