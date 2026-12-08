using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The voice enhancement mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VoiceEnhancementMode>))]
public sealed class VoiceEnhancementMode : OpenStringEnum<VoiceEnhancementMode>
{
    private VoiceEnhancementMode(string value) : base(value)
    {
    }

    public static readonly VoiceEnhancementMode VoiceIsolation = new("VOICE_ISOLATION");

    public static readonly VoiceEnhancementMode NoiseSuppression = new("NOISE_SUPPRESSION");

    public static readonly VoiceEnhancementMode None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onVoiceIsolation,
        Func<TResult> onNoiseSuppression,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIsolation => onVoiceIsolation(),
            _ when this == NoiseSuppression => onNoiseSuppression(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIsolation, Action onNoiseSuppression, Action onNone, Action<string> otherwise)
    {
        if (this == VoiceIsolation) onVoiceIsolation();
        else if (this == NoiseSuppression) onNoiseSuppression();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
