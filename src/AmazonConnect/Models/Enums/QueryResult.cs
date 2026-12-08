using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Describes whether the profile was absent or present in the segment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryResult>))]
public sealed class QueryResult : OpenStringEnum<QueryResult>
{
    private QueryResult(string value) : base(value)
    {
    }

    public static readonly QueryResult Present = new("PRESENT");

    public static readonly QueryResult Absent = new("ABSENT");

    public TResult Match<TResult>(Func<TResult> onPresent, Func<TResult> onAbsent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Present => onPresent(),
            _ when this == Absent => onAbsent(),
            _ => otherwise(Value)
        };

    public void Match(Action onPresent, Action onAbsent, Action<string> otherwise)
    {
        if (this == Present) onPresent();
        else if (this == Absent) onAbsent();
        else otherwise(Value);
    }
}
