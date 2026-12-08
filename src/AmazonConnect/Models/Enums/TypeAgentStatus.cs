using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of agent status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAgentStatus>))]
public sealed class TypeAgentStatus : OpenStringEnum<TypeAgentStatus>
{
    private TypeAgentStatus(string value) : base(value)
    {
    }

    public static readonly TypeAgentStatus Routable = new("ROUTABLE");

    public static readonly TypeAgentStatus Custom = new("CUSTOM");

    public static readonly TypeAgentStatus Offline = new("OFFLINE");

    public TResult Match<TResult>(Func<TResult> onRoutable,
        Func<TResult> onCustom,
        Func<TResult> onOffline,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Routable => onRoutable(),
            _ when this == Custom => onCustom(),
            _ when this == Offline => onOffline(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoutable, Action onCustom, Action onOffline, Action<string> otherwise)
    {
        if (this == Routable) onRoutable();
        else if (this == Custom) onCustom();
        else if (this == Offline) onOffline();
        else otherwise(Value);
    }
}
