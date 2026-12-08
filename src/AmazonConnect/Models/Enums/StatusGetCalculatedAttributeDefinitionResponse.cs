using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Status of the Calculated Attribute creation (whether all historical data has been indexed).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetCalculatedAttributeDefinitionResponse>))]
public sealed class StatusGetCalculatedAttributeDefinitionResponse : OpenStringEnum<StatusGetCalculatedAttributeDefinitionResponse>
{
    private StatusGetCalculatedAttributeDefinitionResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetCalculatedAttributeDefinitionResponse Preparing = new("PREPARING");

    public static readonly StatusGetCalculatedAttributeDefinitionResponse InProgress = new("IN_PROGRESS");

    public static readonly StatusGetCalculatedAttributeDefinitionResponse Completed = new("COMPLETED");

    public static readonly StatusGetCalculatedAttributeDefinitionResponse Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPreparing,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Preparing => onPreparing(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreparing,
        Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Preparing) onPreparing();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
