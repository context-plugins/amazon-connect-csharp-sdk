using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The state of the status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAgentStatusRequest>))]
public sealed class StateAgentStatusRequest : OpenStringEnum<StateAgentStatusRequest>
{
    private StateAgentStatusRequest(string value) : base(value)
    {
    }

    public static readonly StateAgentStatusRequest Enabled = new("ENABLED");

    public static readonly StateAgentStatusRequest Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
