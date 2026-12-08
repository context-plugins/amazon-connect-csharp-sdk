using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The behavior type. USE_DEFAULT_VALUE returns the specified default value. OMIT excludes the field from the output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BehaviorAmazonConnectServiceExtractionDefinitionsApi>))]
public sealed class BehaviorAmazonConnectServiceExtractionDefinitionsApi : OpenStringEnum<BehaviorAmazonConnectServiceExtractionDefinitionsApi>
{
    private BehaviorAmazonConnectServiceExtractionDefinitionsApi(string value) : base(value)
    {
    }

    public static readonly BehaviorAmazonConnectServiceExtractionDefinitionsApi UseDefaultValue = new(
        "USE_DEFAULT_VALUE");

    public static readonly BehaviorAmazonConnectServiceExtractionDefinitionsApi Omit = new("OMIT");

    public TResult Match<TResult>(Func<TResult> onUseDefaultValue,
        Func<TResult> onOmit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UseDefaultValue => onUseDefaultValue(),
            _ when this == Omit => onOmit(),
            _ => otherwise(Value)
        };

    public void Match(Action onUseDefaultValue, Action onOmit, Action<string> otherwise)
    {
        if (this == UseDefaultValue) onUseDefaultValue();
        else if (this == Omit) onOmit();
        else otherwise(Value);
    }
}
