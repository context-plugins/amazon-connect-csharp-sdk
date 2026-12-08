using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The device type to use when sending the message.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeviceType>))]
public sealed class DeviceType : OpenStringEnum<DeviceType>
{
    private DeviceType(string value) : base(value)
    {
    }

    public static readonly DeviceType Gcm = new("GCM");

    public static readonly DeviceType Apns = new("APNS");

    public static readonly DeviceType ApnsSandbox = new("APNS_SANDBOX");

    public TResult Match<TResult>(Func<TResult> onGcm,
        Func<TResult> onApns,
        Func<TResult> onApnsSandbox,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gcm => onGcm(),
            _ when this == Apns => onApns(),
            _ when this == ApnsSandbox => onApnsSandbox(),
            _ => otherwise(Value)
        };

    public void Match(Action onGcm, Action onApns, Action onApnsSandbox, Action<string> otherwise)
    {
        if (this == Gcm) onGcm();
        else if (this == Apns) onApns();
        else if (this == ApnsSandbox) onApnsSandbox();
        else otherwise(Value);
    }
}
