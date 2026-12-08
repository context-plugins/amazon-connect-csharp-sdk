using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResourceTypeVariantJuscbe>))]
public sealed class ResourceTypeVariantJuscbe : OpenStringEnum<ResourceTypeVariantJuscbe>
{
    private ResourceTypeVariantJuscbe(string value) : base(value)
    {
    }

    public static readonly ResourceTypeVariantJuscbe SmsPhoneNumber = new("SMS_PHONE_NUMBER");

    public static readonly ResourceTypeVariantJuscbe InboundEmail = new("INBOUND_EMAIL");

    public static readonly ResourceTypeVariantJuscbe OutboundEmail = new("OUTBOUND_EMAIL");

    public static readonly ResourceTypeVariantJuscbe AnalyticsConnector = new("ANALYTICS_CONNECTOR");

    public static readonly ResourceTypeVariantJuscbe WhatsappMessagingPhoneNumber = new(
        "WHATSAPP_MESSAGING_PHONE_NUMBER");

    public TResult Match<TResult>(Func<TResult> onSmsPhoneNumber,
        Func<TResult> onInboundEmail,
        Func<TResult> onOutboundEmail,
        Func<TResult> onAnalyticsConnector,
        Func<TResult> onWhatsappMessagingPhoneNumber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SmsPhoneNumber => onSmsPhoneNumber(),
            _ when this == InboundEmail => onInboundEmail(),
            _ when this == OutboundEmail => onOutboundEmail(),
            _ when this == AnalyticsConnector => onAnalyticsConnector(),
            _ when this == WhatsappMessagingPhoneNumber => onWhatsappMessagingPhoneNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onSmsPhoneNumber,
        Action onInboundEmail,
        Action onOutboundEmail,
        Action onAnalyticsConnector,
        Action onWhatsappMessagingPhoneNumber,
        Action<string> otherwise)
    {
        if (this == SmsPhoneNumber) onSmsPhoneNumber();
        else if (this == InboundEmail) onInboundEmail();
        else if (this == OutboundEmail) onOutboundEmail();
        else if (this == AnalyticsConnector) onAnalyticsConnector();
        else if (this == WhatsappMessagingPhoneNumber) onWhatsappMessagingPhoneNumber();
        else otherwise(Value);
    }
}
