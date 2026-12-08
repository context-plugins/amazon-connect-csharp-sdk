using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// How the column is treated for model training. Valid values are CATEGORICAL and TEXTUAL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FeatureTypeAmazonConnectServiceRecommenderSchemasApi>))]
public sealed class FeatureTypeAmazonConnectServiceRecommenderSchemasApi : OpenStringEnum<FeatureTypeAmazonConnectServiceRecommenderSchemasApi>
{
    private FeatureTypeAmazonConnectServiceRecommenderSchemasApi(string value) : base(value)
    {
    }

    public static readonly FeatureTypeAmazonConnectServiceRecommenderSchemasApi Textual = new("TEXTUAL");

    public static readonly FeatureTypeAmazonConnectServiceRecommenderSchemasApi Categorical = new("CATEGORICAL");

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
