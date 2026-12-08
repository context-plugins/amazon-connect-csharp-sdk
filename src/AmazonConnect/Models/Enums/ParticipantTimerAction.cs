using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The timer action. Currently only one value is allowed: Unset. It deletes a timer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParticipantTimerAction>))]
public sealed class ParticipantTimerAction : OpenStringEnum<ParticipantTimerAction>
{
    private ParticipantTimerAction(string value) : base(value)
    {
    }

    public static readonly ParticipantTimerAction Unset = new("Unset");

    public TResult Match<TResult>(Func<TResult> onUnset, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unset => onUnset(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnset, Action<string> otherwise)
    {
        if (this == Unset) onUnset();
        else otherwise(Value);
    }
}
