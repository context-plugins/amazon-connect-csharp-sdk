using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplicationType>))]
public sealed class ApplicationType : OpenStringEnum<ApplicationType>
{
    private ApplicationType(string value) : base(value)
    {
    }

    public static readonly ApplicationType Standard = new("STANDARD");

    public static readonly ApplicationType Service = new("SERVICE");

    public static readonly ApplicationType McpServer = new("MCP_SERVER");

    public static readonly ApplicationType A2AServer = new("A2A_SERVER");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onService,
        Func<TResult> onMcpServer,
        Func<TResult> onA2AServer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Service => onService(),
            _ when this == McpServer => onMcpServer(),
            _ when this == A2AServer => onA2AServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard,
        Action onService,
        Action onMcpServer,
        Action onA2AServer,
        Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Service) onService();
        else if (this == McpServer) onMcpServer();
        else if (this == A2AServer) onA2AServer();
        else otherwise(Value);
    }
}
