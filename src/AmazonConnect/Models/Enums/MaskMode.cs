using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The masking mode that determines how redacted content is replaced in the output. Valid values: PII (replaces with the literal string [PII]) | EntityType (replaces with the entity type name, for example [NAME]).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaskMode>))]
public sealed class MaskMode : OpenStringEnum<MaskMode>
{
    private MaskMode(string value) : base(value)
    {
    }

    public static readonly MaskMode Pii = new("PII");

    public static readonly MaskMode EntityType = new("EntityType");

    public TResult Match<TResult>(Func<TResult> onPii, Func<TResult> onEntityType, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pii => onPii(),
            _ when this == EntityType => onEntityType(),
            _ => otherwise(Value)
        };

    public void Match(Action onPii, Action onEntityType, Action<string> otherwise)
    {
        if (this == Pii) onPii();
        else if (this == EntityType) onEntityType();
        else otherwise(Value);
    }
}
