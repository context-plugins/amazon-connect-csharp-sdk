using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The state of the instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceStatus>))]
public sealed class InstanceStatus : OpenStringEnum<InstanceStatus>
{
    private InstanceStatus(string value) : base(value)
    {
    }

    public static readonly InstanceStatus CreationInProgress = new("CREATION_IN_PROGRESS");

    public static readonly InstanceStatus Active = new("ACTIVE");

    public static readonly InstanceStatus CreationFailed = new("CREATION_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreationInProgress,
        Func<TResult> onActive,
        Func<TResult> onCreationFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreationInProgress => onCreationInProgress(),
            _ when this == Active => onActive(),
            _ when this == CreationFailed => onCreationFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreationInProgress, Action onActive, Action onCreationFailed, Action<string> otherwise)
    {
        if (this == CreationInProgress) onCreationInProgress();
        else if (this == Active) onActive();
        else if (this == CreationFailed) onCreationFailed();
        else otherwise(Value);
    }
}
