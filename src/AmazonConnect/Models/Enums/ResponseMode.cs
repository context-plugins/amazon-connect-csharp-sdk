using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The mode in which responses should be sent to the participant.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResponseMode>))]
public sealed class ResponseMode : OpenStringEnum<ResponseMode>
{
    private ResponseMode(string value) : base(value)
    {
    }

    public static readonly ResponseMode Incremental = new("INCREMENTAL");

    public static readonly ResponseMode Complete = new("COMPLETE");

    public TResult Match<TResult>(Func<TResult> onIncremental,
        Func<TResult> onComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Incremental => onIncremental(),
            _ when this == Complete => onComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onIncremental, Action onComplete, Action<string> otherwise)
    {
        if (this == Incremental) onIncremental();
        else if (this == Complete) onComplete();
        else otherwise(Value);
    }
}
