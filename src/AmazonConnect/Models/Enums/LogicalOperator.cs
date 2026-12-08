using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The operator used to combine multiple dimensions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogicalOperator>))]
public sealed class LogicalOperator : OpenStringEnum<LogicalOperator>
{
    private LogicalOperator(string value) : base(value)
    {
    }

    public static readonly LogicalOperator Any = new("ANY");

    public static readonly LogicalOperator All = new("ALL");

    public static readonly LogicalOperator None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onAny,
        Func<TResult> onAll,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Any => onAny(),
            _ when this == All => onAll(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAny, Action onAll, Action onNone, Action<string> otherwise)
    {
        if (this == Any) onAny();
        else if (this == All) onAll();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
