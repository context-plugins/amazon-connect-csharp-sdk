using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The Contact Lens output type to be returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputType>))]
public sealed class OutputType : OpenStringEnum<OutputType>
{
    private OutputType(string value) : base(value)
    {
    }

    public static readonly OutputType Raw = new("Raw");

    public static readonly OutputType Redacted = new("Redacted");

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
