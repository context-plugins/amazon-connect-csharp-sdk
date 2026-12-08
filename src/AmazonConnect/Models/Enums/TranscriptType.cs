using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Transcript type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TranscriptType>))]
public sealed class TranscriptType : OpenStringEnum<TranscriptType>
{
    private TranscriptType(string value) : base(value)
    {
    }

    public static readonly TranscriptType Raw = new("RAW");

    public static readonly TranscriptType Redacted = new("REDACTED");

    public TResult Match<TResult>(Func<TResult> onRaw, Func<TResult> onRedacted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Raw => onRaw(),
            _ when this == Redacted => onRedacted(),
            _ => otherwise(Value)
        };

    public void Match(Action onRaw, Action onRedacted, Action<string> otherwise)
    {
        if (this == Raw) onRaw();
        else if (this == Redacted) onRedacted();
        else otherwise(Value);
    }
}
