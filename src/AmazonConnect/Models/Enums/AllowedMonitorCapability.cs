using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AllowedMonitorCapability>))]
public sealed class AllowedMonitorCapability : OpenStringEnum<AllowedMonitorCapability>
{
    private AllowedMonitorCapability(string value) : base(value)
    {
    }

    public static readonly AllowedMonitorCapability SilentMonitor = new("SILENT_MONITOR");

    public static readonly AllowedMonitorCapability Barge = new("BARGE");

    public TResult Match<TResult>(Func<TResult> onSilentMonitor,
        Func<TResult> onBarge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SilentMonitor => onSilentMonitor(),
            _ when this == Barge => onBarge(),
            _ => otherwise(Value)
        };

    public void Match(Action onSilentMonitor, Action onBarge, Action<string> otherwise)
    {
        if (this == SilentMonitor) onSilentMonitor();
        else if (this == Barge) onBarge();
        else otherwise(Value);
    }
}
