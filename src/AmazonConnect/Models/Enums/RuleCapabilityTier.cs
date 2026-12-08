using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RuleCapabilityTier>))]
public sealed class RuleCapabilityTier : OpenStringEnum<RuleCapabilityTier>
{
    private RuleCapabilityTier(string value) : base(value)
    {
    }

    public static readonly RuleCapabilityTier GenerativeAi = new("GenerativeAI");

    public TResult Match<TResult>(Func<TResult> onGenerativeAi, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GenerativeAi => onGenerativeAi(),
            _ => otherwise(Value)
        };

    public void Match(Action onGenerativeAi, Action<string> otherwise)
    {
        if (this == GenerativeAi) onGenerativeAi();
        else otherwise(Value);
    }
}
