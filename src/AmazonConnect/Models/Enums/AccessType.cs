using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The value's access type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessType>))]
public sealed class AccessType : OpenStringEnum<AccessType>
{
    private AccessType(string value) : base(value)
    {
    }

    public static readonly AccessType Allow = new("ALLOW");

    public TResult Match<TResult>(Func<TResult> onAllow, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allow => onAllow(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllow, Action<string> otherwise)
    {
        if (this == Allow) onAllow();
        else otherwise(Value);
    }
}
