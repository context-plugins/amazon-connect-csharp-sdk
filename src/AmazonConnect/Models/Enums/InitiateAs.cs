using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Initial state of the contact when it's created. Only TASK channel contacts can be initiated with COMPLETED state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InitiateAs>))]
public sealed class InitiateAs : OpenStringEnum<InitiateAs>
{
    private InitiateAs(string value) : base(value)
    {
    }

    public static readonly InitiateAs ConnectedToUser = new("CONNECTED_TO_USER");

    public static readonly InitiateAs Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onConnectedToUser,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConnectedToUser => onConnectedToUser(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnectedToUser, Action onCompleted, Action<string> otherwise)
    {
        if (this == ConnectedToUser) onConnectedToUser();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
