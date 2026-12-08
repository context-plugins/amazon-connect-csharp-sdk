using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The semantic meaning of the field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FeatureType>))]
public sealed class FeatureType : OpenStringEnum<FeatureType>
{
    private FeatureType(string value) : base(value)
    {
    }

    public static readonly FeatureType Textual = new("TEXTUAL");

    public static readonly FeatureType Categorical = new("CATEGORICAL");

    public TResult Match<TResult>(Func<TResult> onTextual,
        Func<TResult> onCategorical,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Textual => onTextual(),
            _ when this == Categorical => onCategorical(),
            _ => otherwise(Value)
        };

    public void Match(Action onTextual, Action onCategorical, Action<string> otherwise)
    {
        if (this == Textual) onTextual();
        else if (this == Categorical) onCategorical();
        else otherwise(Value);
    }
}
