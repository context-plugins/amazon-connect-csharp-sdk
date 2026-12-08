using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of recording being operated on.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContactRecordingType>))]
public sealed class ContactRecordingType : OpenStringEnum<ContactRecordingType>
{
    private ContactRecordingType(string value) : base(value)
    {
    }

    public static readonly ContactRecordingType Agent = new("AGENT");

    public static readonly ContactRecordingType Ivr = new("IVR");

    public static readonly ContactRecordingType Screen = new("SCREEN");

    public TResult Match<TResult>(Func<TResult> onAgent,
        Func<TResult> onIvr,
        Func<TResult> onScreen,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Agent => onAgent(),
            _ when this == Ivr => onIvr(),
            _ when this == Screen => onScreen(),
            _ => otherwise(Value)
        };

    public void Match(Action onAgent, Action onIvr, Action onScreen, Action<string> otherwise)
    {
        if (this == Agent) onAgent();
        else if (this == Ivr) onIvr();
        else if (this == Screen) onScreen();
        else otherwise(Value);
    }
}
