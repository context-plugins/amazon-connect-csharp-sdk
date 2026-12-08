using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The key of the attribute.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeKey>))]
public sealed class AttributeKey : OpenStringEnum<AttributeKey>
{
    private AttributeKey(string value) : base(value)
    {
    }

    public static readonly AttributeKey ContactAgentId = new("ContactAgentId");

    public TResult Match<TResult>(Func<TResult> onContactAgentId, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContactAgentId => onContactAgentId(),
            _ => otherwise(Value)
        };

    public void Match(Action onContactAgentId, Action<string> otherwise)
    {
        if (this == ContactAgentId) onContactAgentId();
        else otherwise(Value);
    }
}
