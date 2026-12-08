using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Only Type we support is MCP.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFlowModule>))]
public sealed class TypeFlowModule : OpenStringEnum<TypeFlowModule>
{
    private TypeFlowModule(string value) : base(value)
    {
    }

    public static readonly TypeFlowModule Mcp = new("MCP");

    public TResult Match<TResult>(Func<TResult> onMcp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mcp => onMcp(),
            _ => otherwise(Value)
        };

    public void Match(Action onMcp, Action<string> otherwise)
    {
        if (this == Mcp) onMcp();
        else otherwise(Value);
    }
}
