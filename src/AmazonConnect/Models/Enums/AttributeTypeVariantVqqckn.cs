using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AttributeTypeVariantVqqckn>))]
public sealed class AttributeTypeVariantVqqckn : OpenStringEnum<AttributeTypeVariantVqqckn>
{
    private AttributeTypeVariantVqqckn(string value) : base(value)
    {
    }

    public static readonly AttributeTypeVariantVqqckn InboundCalls = new("INBOUND_CALLS");

    public static readonly AttributeTypeVariantVqqckn OutboundCalls = new("OUTBOUND_CALLS");

    public static readonly AttributeTypeVariantVqqckn ContactflowLogs = new("CONTACTFLOW_LOGS");

    public static readonly AttributeTypeVariantVqqckn ContactLens = new("CONTACT_LENS");

    public static readonly AttributeTypeVariantVqqckn AutoResolveBestVoices = new("AUTO_RESOLVE_BEST_VOICES");

    public static readonly AttributeTypeVariantVqqckn UseCustomTtsVoices = new("USE_CUSTOM_TTS_VOICES");

    public static readonly AttributeTypeVariantVqqckn EarlyMedia = new("EARLY_MEDIA");

    public static readonly AttributeTypeVariantVqqckn MultiPartyConference = new("MULTI_PARTY_CONFERENCE");

    public static readonly AttributeTypeVariantVqqckn AutoMuteAgentOnHold = new("AUTO_MUTE_AGENT_ON_HOLD");

    public static readonly AttributeTypeVariantVqqckn HighVolumeOutbound = new("HIGH_VOLUME_OUTBOUND");

    public static readonly AttributeTypeVariantVqqckn EnhancedContactMonitoring = new("ENHANCED_CONTACT_MONITORING");

    public static readonly AttributeTypeVariantVqqckn EnhancedChatMonitoring = new("ENHANCED_CHAT_MONITORING");

    public static readonly AttributeTypeVariantVqqckn MultiPartyChatConference = new("MULTI_PARTY_CHAT_CONFERENCE");

    public static readonly AttributeTypeVariantVqqckn MessageStreaming = new("MESSAGE_STREAMING");

    public TResult Match<TResult>(Func<TResult> onInboundCalls,
        Func<TResult> onOutboundCalls,
        Func<TResult> onContactflowLogs,
        Func<TResult> onContactLens,
        Func<TResult> onAutoResolveBestVoices,
        Func<TResult> onUseCustomTtsVoices,
        Func<TResult> onEarlyMedia,
        Func<TResult> onMultiPartyConference,
        Func<TResult> onAutoMuteAgentOnHold,
        Func<TResult> onHighVolumeOutbound,
        Func<TResult> onEnhancedContactMonitoring,
        Func<TResult> onEnhancedChatMonitoring,
        Func<TResult> onMultiPartyChatConference,
        Func<TResult> onMessageStreaming,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InboundCalls => onInboundCalls(),
            _ when this == OutboundCalls => onOutboundCalls(),
            _ when this == ContactflowLogs => onContactflowLogs(),
            _ when this == ContactLens => onContactLens(),
            _ when this == AutoResolveBestVoices => onAutoResolveBestVoices(),
            _ when this == UseCustomTtsVoices => onUseCustomTtsVoices(),
            _ when this == EarlyMedia => onEarlyMedia(),
            _ when this == MultiPartyConference => onMultiPartyConference(),
            _ when this == AutoMuteAgentOnHold => onAutoMuteAgentOnHold(),
            _ when this == HighVolumeOutbound => onHighVolumeOutbound(),
            _ when this == EnhancedContactMonitoring => onEnhancedContactMonitoring(),
            _ when this == EnhancedChatMonitoring => onEnhancedChatMonitoring(),
            _ when this == MultiPartyChatConference => onMultiPartyChatConference(),
            _ when this == MessageStreaming => onMessageStreaming(),
            _ => otherwise(Value)
        };

    public void Match(Action onInboundCalls,
        Action onOutboundCalls,
        Action onContactflowLogs,
        Action onContactLens,
        Action onAutoResolveBestVoices,
        Action onUseCustomTtsVoices,
        Action onEarlyMedia,
        Action onMultiPartyConference,
        Action onAutoMuteAgentOnHold,
        Action onHighVolumeOutbound,
        Action onEnhancedContactMonitoring,
        Action onEnhancedChatMonitoring,
        Action onMultiPartyChatConference,
        Action onMessageStreaming,
        Action<string> otherwise)
    {
        if (this == InboundCalls) onInboundCalls();
        else if (this == OutboundCalls) onOutboundCalls();
        else if (this == ContactflowLogs) onContactflowLogs();
        else if (this == ContactLens) onContactLens();
        else if (this == AutoResolveBestVoices) onAutoResolveBestVoices();
        else if (this == UseCustomTtsVoices) onUseCustomTtsVoices();
        else if (this == EarlyMedia) onEarlyMedia();
        else if (this == MultiPartyConference) onMultiPartyConference();
        else if (this == AutoMuteAgentOnHold) onAutoMuteAgentOnHold();
        else if (this == HighVolumeOutbound) onHighVolumeOutbound();
        else if (this == EnhancedContactMonitoring) onEnhancedContactMonitoring();
        else if (this == EnhancedChatMonitoring) onEnhancedChatMonitoring();
        else if (this == MultiPartyChatConference) onMultiPartyChatConference();
        else if (this == MessageStreaming) onMessageStreaming();
        else otherwise(Value);
    }
}
