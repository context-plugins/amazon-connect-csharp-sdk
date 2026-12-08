using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of entry point.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeTestCaseEntryPoint>))]
public sealed class TypeTestCaseEntryPoint : OpenStringEnum<TypeTestCaseEntryPoint>
{
    private TypeTestCaseEntryPoint(string value) : base(value)
    {
    }

    public static readonly TypeTestCaseEntryPoint VoiceCall = new("VOICE_CALL");

    public static readonly TypeTestCaseEntryPoint Chat = new("CHAT");

    public TResult Match<TResult>(Func<TResult> onVoiceCall, Func<TResult> onChat, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceCall => onVoiceCall(),
            _ when this == Chat => onChat(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceCall, Action onChat, Action<string> otherwise)
    {
        if (this == VoiceCall) onVoiceCall();
        else if (this == Chat) onChat();
        else otherwise(Value);
    }
}
