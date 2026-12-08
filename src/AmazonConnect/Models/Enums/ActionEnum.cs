using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// An enablement action that if condition is satisfied.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum Disable = new("DISABLE");

    public static readonly ActionEnum Enable = new("ENABLE");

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
