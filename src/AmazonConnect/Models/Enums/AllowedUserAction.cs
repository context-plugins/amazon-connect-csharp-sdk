using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AllowedUserAction>))]
public sealed class AllowedUserAction : OpenStringEnum<AllowedUserAction>
{
    private AllowedUserAction(string value) : base(value)
    {
    }

    public static readonly AllowedUserAction Call = new("CALL");

    public static readonly AllowedUserAction Discard = new("DISCARD");

    public TResult Match<TResult>(Func<TResult> onCall, Func<TResult> onDiscard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Call => onCall(),
            _ when this == Discard => onDiscard(),
            _ => otherwise(Value)
        };

    public void Match(Action onCall, Action onDiscard, Action<string> otherwise)
    {
        if (this == Call) onCall();
        else if (this == Discard) onDiscard();
        else otherwise(Value);
    }
}
