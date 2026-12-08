using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Indicates how the contact was initiated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InitiationMethod>))]
public sealed class InitiationMethod : OpenStringEnum<InitiationMethod>
{
    private InitiationMethod(string value) : base(value)
    {
    }

    public static readonly InitiationMethod Inbound = new("INBOUND");

    public static readonly InitiationMethod Outbound = new("OUTBOUND");

    public static readonly InitiationMethod Transfer = new("TRANSFER");

    public static readonly InitiationMethod QueueTransfer = new("QUEUE_TRANSFER");

    public static readonly InitiationMethod Callback = new("CALLBACK");

    public static readonly InitiationMethod Api = new("API");

    public static readonly InitiationMethod Disconnect = new("DISCONNECT");

    public static readonly InitiationMethod Monitor = new("MONITOR");

    public static readonly InitiationMethod ExternalOutbound = new("EXTERNAL_OUTBOUND");

    public static readonly InitiationMethod WebrtcApi = new("WEBRTC_API");

    public static readonly InitiationMethod AgentReply = new("AGENT_REPLY");

    public static readonly InitiationMethod Flow = new("FLOW");

    public TResult Match<TResult>(Func<TResult> onInbound,
        Func<TResult> onOutbound,
        Func<TResult> onTransfer,
        Func<TResult> onQueueTransfer,
        Func<TResult> onCallback,
        Func<TResult> onApi,
        Func<TResult> onDisconnect,
        Func<TResult> onMonitor,
        Func<TResult> onExternalOutbound,
        Func<TResult> onWebrtcApi,
        Func<TResult> onAgentReply,
        Func<TResult> onFlow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inbound => onInbound(),
            _ when this == Outbound => onOutbound(),
            _ when this == Transfer => onTransfer(),
            _ when this == QueueTransfer => onQueueTransfer(),
            _ when this == Callback => onCallback(),
            _ when this == Api => onApi(),
            _ when this == Disconnect => onDisconnect(),
            _ when this == Monitor => onMonitor(),
            _ when this == ExternalOutbound => onExternalOutbound(),
            _ when this == WebrtcApi => onWebrtcApi(),
            _ when this == AgentReply => onAgentReply(),
            _ when this == Flow => onFlow(),
            _ => otherwise(Value)
        };

    public void Match(Action onInbound,
        Action onOutbound,
        Action onTransfer,
        Action onQueueTransfer,
        Action onCallback,
        Action onApi,
        Action onDisconnect,
        Action onMonitor,
        Action onExternalOutbound,
        Action onWebrtcApi,
        Action onAgentReply,
        Action onFlow,
        Action<string> otherwise)
    {
        if (this == Inbound) onInbound();
        else if (this == Outbound) onOutbound();
        else if (this == Transfer) onTransfer();
        else if (this == QueueTransfer) onQueueTransfer();
        else if (this == Callback) onCallback();
        else if (this == Api) onApi();
        else if (this == Disconnect) onDisconnect();
        else if (this == Monitor) onMonitor();
        else if (this == ExternalOutbound) onExternalOutbound();
        else if (this == WebrtcApi) onWebrtcApi();
        else if (this == AgentReply) onAgentReply();
        else if (this == Flow) onFlow();
        else otherwise(Value);
    }
}
