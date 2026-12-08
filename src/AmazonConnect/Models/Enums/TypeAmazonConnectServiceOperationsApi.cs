using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of the AI agent. The valid value is THIRD_PARTY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonConnectServiceOperationsApi>))]
public sealed class TypeAmazonConnectServiceOperationsApi : OpenStringEnum<TypeAmazonConnectServiceOperationsApi>
{
    private TypeAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonConnectServiceOperationsApi ThirdParty = new("THIRD_PARTY");

    public TResult Match<TResult>(Func<TResult> onThirdParty, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ThirdParty => onThirdParty(),
            _ => otherwise(Value)
        };

    public void Match(Action onThirdParty, Action<string> otherwise)
    {
        if (this == ThirdParty) onThirdParty();
        else otherwise(Value);
    }
}
