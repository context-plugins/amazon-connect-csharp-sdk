using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The reason for the current status of the upload job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusReasonUploadJobItem>))]
public sealed class StatusReasonUploadJobItem : OpenStringEnum<StatusReasonUploadJobItem>
{
    private StatusReasonUploadJobItem(string value) : base(value)
    {
    }

    public static readonly StatusReasonUploadJobItem ValidationFailure = new("VALIDATION_FAILURE");

    public static readonly StatusReasonUploadJobItem InternalFailure = new("INTERNAL_FAILURE");

    public TResult Match<TResult>(Func<TResult> onValidationFailure,
        Func<TResult> onInternalFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ValidationFailure => onValidationFailure(),
            _ when this == InternalFailure => onInternalFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onValidationFailure, Action onInternalFailure, Action<string> otherwise)
    {
        if (this == ValidationFailure) onValidationFailure();
        else if (this == InternalFailure) onInternalFailure();
        else otherwise(Value);
    }
}
