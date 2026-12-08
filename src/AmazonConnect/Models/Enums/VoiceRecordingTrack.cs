using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Identifies which track is being recorded.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VoiceRecordingTrack>))]
public sealed class VoiceRecordingTrack : OpenStringEnum<VoiceRecordingTrack>
{
    private VoiceRecordingTrack(string value) : base(value)
    {
    }

    public static readonly VoiceRecordingTrack FromAgent = new("FROM_AGENT");

    public static readonly VoiceRecordingTrack ToAgent = new("TO_AGENT");

    public static readonly VoiceRecordingTrack All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onFromAgent,
        Func<TResult> onToAgent,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FromAgent => onFromAgent(),
            _ when this == ToAgent => onToAgent(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onFromAgent, Action onToAgent, Action onAll, Action<string> otherwise)
    {
        if (this == FromAgent) onFromAgent();
        else if (this == ToAgent) onToAgent();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
