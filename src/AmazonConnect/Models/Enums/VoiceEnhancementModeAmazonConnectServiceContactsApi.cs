using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The voice enhancement mode used by the agent as the call is ending. Valid values: VOICE_ISOLATION | NOISE_SUPPRESSION | NONE. A value of null indicates this mode has not yet been set for this user.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VoiceEnhancementModeAmazonConnectServiceContactsApi>))]
public sealed class VoiceEnhancementModeAmazonConnectServiceContactsApi : OpenStringEnum<VoiceEnhancementModeAmazonConnectServiceContactsApi>
{
    private VoiceEnhancementModeAmazonConnectServiceContactsApi(string value) : base(value)
    {
    }

    public static readonly VoiceEnhancementModeAmazonConnectServiceContactsApi VoiceIsolation = new("VOICE_ISOLATION");

    public static readonly VoiceEnhancementModeAmazonConnectServiceContactsApi NoiseSuppression = new(
        "NOISE_SUPPRESSION");

    public static readonly VoiceEnhancementModeAmazonConnectServiceContactsApi None = new("NONE");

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
