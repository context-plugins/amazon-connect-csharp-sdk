using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// An enablement action that if condition is not satisfied.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultAction>))]
public sealed class DefaultAction : OpenStringEnum<DefaultAction>
{
    private DefaultAction(string value) : base(value)
    {
    }

    public static readonly DefaultAction Disable = new("DISABLE");

    public static readonly DefaultAction Enable = new("ENABLE");

    public TResult Match<TResult>(Func<TResult> onDisable, Func<TResult> onEnable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disable => onDisable(),
            _ when this == Enable => onEnable(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisable, Action onEnable, Action<string> otherwise)
    {
        if (this == Disable) onDisable();
        else if (this == Enable) onEnable();
        else otherwise(Value);
    }
}
