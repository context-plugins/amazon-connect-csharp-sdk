using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The current state of the custom vocabulary.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateCreationinprogress>))]
public sealed class StateCreationinprogress : OpenStringEnum<StateCreationinprogress>
{
    private StateCreationinprogress(string value) : base(value)
    {
    }

    public static readonly StateCreationinprogress CreationInProgress = new("CREATION_IN_PROGRESS");

    public static readonly StateCreationinprogress Active = new("ACTIVE");

    public static readonly StateCreationinprogress CreationFailed = new("CREATION_FAILED");

    public static readonly StateCreationinprogress DeleteInProgress = new("DELETE_IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onCreationInProgress,
        Func<TResult> onActive,
        Func<TResult> onCreationFailed,
        Func<TResult> onDeleteInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreationInProgress => onCreationInProgress(),
            _ when this == Active => onActive(),
            _ when this == CreationFailed => onCreationFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreationInProgress,
        Action onActive,
        Action onCreationFailed,
        Action onDeleteInProgress,
        Action<string> otherwise)
    {
        if (this == CreationInProgress) onCreationInProgress();
        else if (this == Active) onActive();
        else if (this == CreationFailed) onCreationFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else otherwise(Value);
    }
}
