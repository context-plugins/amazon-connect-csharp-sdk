using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Type of Application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeApplication>))]
public sealed class TypeApplication : OpenStringEnum<TypeApplication>
{
    private TypeApplication(string value) : base(value)
    {
    }

    public static readonly TypeApplication Mcp = new("MCP");

    public static readonly TypeApplication ThirdPartyApplication = new("THIRD_PARTY_APPLICATION");

    public TResult Match<TResult>(Func<TResult> onMcp,
        Func<TResult> onThirdPartyApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mcp => onMcp(),
            _ when this == ThirdPartyApplication => onThirdPartyApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onMcp, Action onThirdPartyApplication, Action<string> otherwise)
    {
        if (this == Mcp) onMcp();
        else if (this == ThirdPartyApplication) onThirdPartyApplication();
        else otherwise(Value);
    }
}
