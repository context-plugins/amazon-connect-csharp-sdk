using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Only supported type is AI_AGENT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntityTypeUser>))]
public sealed class EntityTypeUser : OpenStringEnum<EntityTypeUser>
{
    private EntityTypeUser(string value) : base(value)
    {
    }

    public static readonly EntityTypeUser User = new("USER");

    public static readonly EntityTypeUser AiAgent = new("AI_AGENT");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onAiAgent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == AiAgent => onAiAgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onAiAgent, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == AiAgent) onAiAgent();
        else otherwise(Value);
    }
}
