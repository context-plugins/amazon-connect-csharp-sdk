using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The state of the flow.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateCondition>))]
public sealed class StateCondition : OpenStringEnum<StateCondition>
{
    private StateCondition(string value) : base(value)
    {
    }

    public static readonly StateCondition Active = new("ACTIVE");

    public static readonly StateCondition Archived = new("ARCHIVED");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onArchived, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Archived => onArchived(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onArchived, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Archived) onArchived();
        else otherwise(Value);
    }
}
