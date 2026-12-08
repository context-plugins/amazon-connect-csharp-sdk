using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ApplicationTypeListApplications>))]
public sealed class ApplicationTypeListApplications : OpenStringEnum<ApplicationTypeListApplications>
{
    private ApplicationTypeListApplications(string value) : base(value)
    {
    }

    public static readonly ApplicationTypeListApplications Standard = new("STANDARD");

    public static readonly ApplicationTypeListApplications Service = new("SERVICE");

    public static readonly ApplicationTypeListApplications McpServer = new("MCP_SERVER");

    public static readonly ApplicationTypeListApplications A2AServer = new("A2A_SERVER");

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
