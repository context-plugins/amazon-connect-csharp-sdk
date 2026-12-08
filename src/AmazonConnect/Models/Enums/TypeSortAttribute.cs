using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of attribute (e.g., profile, calculated).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeSortAttribute>))]
public sealed class TypeSortAttribute : OpenStringEnum<TypeSortAttribute>
{
    private TypeSortAttribute(string value) : base(value)
    {
    }

    public static readonly TypeSortAttribute Profile = new("PROFILE");

    public static readonly TypeSortAttribute Calculated = new("CALCULATED");

    public TResult Match<TResult>(Func<TResult> onProfile,
        Func<TResult> onCalculated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Profile => onProfile(),
            _ when this == Calculated => onCalculated(),
            _ => otherwise(Value)
        };

    public void Match(Action onProfile, Action onCalculated, Action<string> otherwise)
    {
        if (this == Profile) onProfile();
        else if (this == Calculated) onCalculated();
        else otherwise(Value);
    }
}
