using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DisconnectOnCustomerExit>))]
public sealed class DisconnectOnCustomerExit : OpenStringEnum<DisconnectOnCustomerExit>
{
    private DisconnectOnCustomerExit(string value) : base(value)
    {
    }

    public static readonly DisconnectOnCustomerExit Agent = new("AGENT");

    public TResult Match<TResult>(Func<TResult> onAgent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Agent => onAgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onAgent, Action<string> otherwise)
    {
        if (this == Agent) onAgent();
        else otherwise(Value);
    }
}
