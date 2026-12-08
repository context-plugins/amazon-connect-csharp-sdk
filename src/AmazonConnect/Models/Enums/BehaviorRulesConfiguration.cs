using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Controls whether Contact Lens rules are evaluated for the contact. Valid values: Enable | Disable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BehaviorRulesConfiguration>))]
public sealed class BehaviorRulesConfiguration : OpenStringEnum<BehaviorRulesConfiguration>
{
    private BehaviorRulesConfiguration(string value) : base(value)
    {
    }

    public static readonly BehaviorRulesConfiguration Enable = new("Enable");

    public static readonly BehaviorRulesConfiguration Disable = new("Disable");

    public TResult Match<TResult>(Func<TResult> onEnable, Func<TResult> onDisable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}
