using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The format in which the segment will be exported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataFormat>))]
public sealed class DataFormat : OpenStringEnum<DataFormat>
{
    private DataFormat(string value) : base(value)
    {
    }

    public static readonly DataFormat Csv = new("CSV");

    public static readonly DataFormat Jsonl = new("JSONL");

    public static readonly DataFormat Orc = new("ORC");

    public TResult Match<TResult>(Func<TResult> onCsv,
        Func<TResult> onJsonl,
        Func<TResult> onOrc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Csv => onCsv(),
            _ when this == Jsonl => onJsonl(),
            _ when this == Orc => onOrc(),
            _ => otherwise(Value)
        };

    public void Match(Action onCsv, Action onJsonl, Action onOrc, Action<string> otherwise)
    {
        if (this == Csv) onCsv();
        else if (this == Jsonl) onJsonl();
        else if (this == Orc) onOrc();
        else otherwise(Value);
    }
}
