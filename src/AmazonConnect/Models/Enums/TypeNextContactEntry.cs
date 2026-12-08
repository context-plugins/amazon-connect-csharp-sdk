using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of the next contact entry.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeNextContactEntry>))]
public sealed class TypeNextContactEntry : OpenStringEnum<TypeNextContactEntry>
{
    private TypeNextContactEntry(string value) : base(value)
    {
    }

    public static readonly TypeNextContactEntry QuickConnect = new("QUICK_CONNECT");

    public TResult Match<TResult>(Func<TResult> onQuickConnect, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == QuickConnect => onQuickConnect(),
            _ => otherwise(Value)
        };

    public void Match(Action onQuickConnect, Action<string> otherwise)
    {
        if (this == QuickConnect) onQuickConnect();
        else otherwise(Value);
    }
}
