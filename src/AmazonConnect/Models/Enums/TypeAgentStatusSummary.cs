using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of the agent status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAgentStatusSummary>))]
public sealed class TypeAgentStatusSummary : OpenStringEnum<TypeAgentStatusSummary>
{
    private TypeAgentStatusSummary(string value) : base(value)
    {
    }

    public static readonly TypeAgentStatusSummary Routable = new("ROUTABLE");

    public static readonly TypeAgentStatusSummary Custom = new("CUSTOM");

    public static readonly TypeAgentStatusSummary Offline = new("OFFLINE");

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
