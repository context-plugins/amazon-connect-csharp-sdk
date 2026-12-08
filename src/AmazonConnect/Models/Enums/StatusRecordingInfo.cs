using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the recording/transcript.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRecordingInfo>))]
public sealed class StatusRecordingInfo : OpenStringEnum<StatusRecordingInfo>
{
    private StatusRecordingInfo(string value) : base(value)
    {
    }

    public static readonly StatusRecordingInfo Available = new("AVAILABLE");

    public static readonly StatusRecordingInfo Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onDeleted, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
