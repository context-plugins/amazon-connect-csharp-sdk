using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The automation answer source type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceType>))]
public sealed class SourceType : OpenStringEnum<SourceType>
{
    private SourceType(string value) : base(value)
    {
    }

    public static readonly SourceType ContactLensData = new("CONTACT_LENS_DATA");

    public static readonly SourceType GenAi = new("GEN_AI");

    public TResult Match<TResult>(Func<TResult> onContactLensData,
        Func<TResult> onGenAi,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContactLensData => onContactLensData(),
            _ when this == GenAi => onGenAi(),
            _ => otherwise(Value)
        };

    public void Match(Action onContactLensData, Action onGenAi, Action<string> otherwise)
    {
        if (this == ContactLensData) onContactLensData();
        else if (this == GenAi) onGenAi();
        else otherwise(Value);
    }
}
