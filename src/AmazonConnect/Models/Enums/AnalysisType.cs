using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Type of analysis used to provide suggested answer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnalysisType>))]
public sealed class AnalysisType : OpenStringEnum<AnalysisType>
{
    private AnalysisType(string value) : base(value)
    {
    }

    public static readonly AnalysisType ContactLensData = new("CONTACT_LENS_DATA");

    public static readonly AnalysisType GenAi = new("GEN_AI");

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
