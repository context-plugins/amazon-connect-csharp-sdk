using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of resource association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeAmazonConnectServiceOperationsApi>))]
public sealed class ResourceTypeAmazonConnectServiceOperationsApi : OpenStringEnum<ResourceTypeAmazonConnectServiceOperationsApi>
{
    private ResourceTypeAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly ResourceTypeAmazonConnectServiceOperationsApi WhatsappMessagingPhoneNumber = new(
        "WHATSAPP_MESSAGING_PHONE_NUMBER");

    public static readonly ResourceTypeAmazonConnectServiceOperationsApi VoicePhoneNumber = new("VOICE_PHONE_NUMBER");

    public static readonly ResourceTypeAmazonConnectServiceOperationsApi InboundEmail = new("INBOUND_EMAIL");

    public static readonly ResourceTypeAmazonConnectServiceOperationsApi OutboundEmail = new("OUTBOUND_EMAIL");

    public static readonly ResourceTypeAmazonConnectServiceOperationsApi AnalyticsConnector = new(
        "ANALYTICS_CONNECTOR");

    public TResult Match<TResult>(Func<TResult> onWhatsappMessagingPhoneNumber,
        Func<TResult> onVoicePhoneNumber,
        Func<TResult> onInboundEmail,
        Func<TResult> onOutboundEmail,
        Func<TResult> onAnalyticsConnector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WhatsappMessagingPhoneNumber => onWhatsappMessagingPhoneNumber(),
            _ when this == VoicePhoneNumber => onVoicePhoneNumber(),
            _ when this == InboundEmail => onInboundEmail(),
            _ when this == OutboundEmail => onOutboundEmail(),
            _ when this == AnalyticsConnector => onAnalyticsConnector(),
            _ => otherwise(Value)
        };

    public void Match(Action onWhatsappMessagingPhoneNumber,
        Action onVoicePhoneNumber,
        Action onInboundEmail,
        Action onOutboundEmail,
        Action onAnalyticsConnector,
        Action<string> otherwise)
    {
        if (this == WhatsappMessagingPhoneNumber) onWhatsappMessagingPhoneNumber();
        else if (this == VoicePhoneNumber) onVoicePhoneNumber();
        else if (this == InboundEmail) onInboundEmail();
        else if (this == OutboundEmail) onOutboundEmail();
        else if (this == AnalyticsConnector) onAnalyticsConnector();
        else otherwise(Value);
    }
}
