using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Defines how to interact with the profiles found in the current filtering.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGroup>))]
public sealed class TypeGroup : OpenStringEnum<TypeGroup>
{
    private TypeGroup(string value) : base(value)
    {
    }

    public static readonly TypeGroup All = new("ALL");

    public static readonly TypeGroup Any = new("ANY");

    public static readonly TypeGroup None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onAny,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Any => onAny(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onAny, Action onNone, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Any) onAny();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
