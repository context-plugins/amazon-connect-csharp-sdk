using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ContactFlowTypeListContactFlows>))]
public sealed class ContactFlowTypeListContactFlows : OpenStringEnum<ContactFlowTypeListContactFlows>
{
    private ContactFlowTypeListContactFlows(string value) : base(value)
    {
    }

    public static readonly ContactFlowTypeListContactFlows ContactFlow = new("CONTACT_FLOW");

    public static readonly ContactFlowTypeListContactFlows CustomerQueue = new("CUSTOMER_QUEUE");

    public static readonly ContactFlowTypeListContactFlows CustomerHold = new("CUSTOMER_HOLD");

    public static readonly ContactFlowTypeListContactFlows CustomerWhisper = new("CUSTOMER_WHISPER");

    public static readonly ContactFlowTypeListContactFlows AgentHold = new("AGENT_HOLD");

    public static readonly ContactFlowTypeListContactFlows AgentWhisper = new("AGENT_WHISPER");

    public static readonly ContactFlowTypeListContactFlows OutboundWhisper = new("OUTBOUND_WHISPER");

    public static readonly ContactFlowTypeListContactFlows AgentTransfer = new("AGENT_TRANSFER");

    public static readonly ContactFlowTypeListContactFlows QueueTransfer = new("QUEUE_TRANSFER");

    public static readonly ContactFlowTypeListContactFlows Campaign = new("CAMPAIGN");

    public TResult Match<TResult>(Func<TResult> onContactFlow,
        Func<TResult> onCustomerQueue,
        Func<TResult> onCustomerHold,
        Func<TResult> onCustomerWhisper,
        Func<TResult> onAgentHold,
        Func<TResult> onAgentWhisper,
        Func<TResult> onOutboundWhisper,
        Func<TResult> onAgentTransfer,
        Func<TResult> onQueueTransfer,
        Func<TResult> onCampaign,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContactFlow => onContactFlow(),
            _ when this == CustomerQueue => onCustomerQueue(),
            _ when this == CustomerHold => onCustomerHold(),
            _ when this == CustomerWhisper => onCustomerWhisper(),
            _ when this == AgentHold => onAgentHold(),
            _ when this == AgentWhisper => onAgentWhisper(),
            _ when this == OutboundWhisper => onOutboundWhisper(),
            _ when this == AgentTransfer => onAgentTransfer(),
            _ when this == QueueTransfer => onQueueTransfer(),
            _ when this == Campaign => onCampaign(),
            _ => otherwise(Value)
        };

    public void Match(Action onContactFlow,
        Action onCustomerQueue,
        Action onCustomerHold,
        Action onCustomerWhisper,
        Action onAgentHold,
        Action onAgentWhisper,
        Action onOutboundWhisper,
        Action onAgentTransfer,
        Action onQueueTransfer,
        Action onCampaign,
        Action<string> otherwise)
    {
        if (this == ContactFlow) onContactFlow();
        else if (this == CustomerQueue) onCustomerQueue();
        else if (this == CustomerHold) onCustomerHold();
        else if (this == CustomerWhisper) onCustomerWhisper();
        else if (this == AgentHold) onAgentHold();
        else if (this == AgentWhisper) onAgentWhisper();
        else if (this == OutboundWhisper) onOutboundWhisper();
        else if (this == AgentTransfer) onAgentTransfer();
        else if (this == QueueTransfer) onQueueTransfer();
        else if (this == Campaign) onCampaign();
        else otherwise(Value);
    }
}
