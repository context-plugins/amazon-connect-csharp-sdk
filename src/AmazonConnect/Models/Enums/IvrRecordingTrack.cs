using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Identifies which IVR track is being recorded. One and only one of the track configurations should be presented in the request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IvrRecordingTrack>))]
public sealed class IvrRecordingTrack : OpenStringEnum<IvrRecordingTrack>
{
    private IvrRecordingTrack(string value) : base(value)
    {
    }

    public static readonly IvrRecordingTrack All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action<string> otherwise)
    {
        if (this == All) onAll();
        else otherwise(Value);
    }
}
