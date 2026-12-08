using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The redaction output policy that determines which versions of the transcript are stored. Valid values: None | RedactedOnly | RedactedAndOriginal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Policy>))]
public sealed class Policy : OpenStringEnum<Policy>
{
    private Policy(string value) : base(value)
    {
    }

    public static readonly Policy None = new("None");

    public static readonly Policy RedactedOnly = new("RedactedOnly");

    public static readonly Policy RedactedAndOriginal = new("RedactedAndOriginal");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onRedactedOnly,
        Func<TResult> onRedactedAndOriginal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == RedactedOnly => onRedactedOnly(),
            _ when this == RedactedAndOriginal => onRedactedAndOriginal(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onRedactedOnly, Action onRedactedAndOriginal, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == RedactedOnly) onRedactedOnly();
        else if (this == RedactedAndOriginal) onRedactedAndOriginal();
        else otherwise(Value);
    }
}
