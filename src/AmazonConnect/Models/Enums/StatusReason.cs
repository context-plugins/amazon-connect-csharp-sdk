using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The reason for the current status of the upload job. Possible reasons: VALIDATION_FAILURE: The upload job has encountered an error or issue and was unable to complete the profile data ingestion. INTERNAL_FAILURE: Failure caused from service side
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusReason>))]
public sealed class StatusReason : OpenStringEnum<StatusReason>
{
    private StatusReason(string value) : base(value)
    {
    }

    public static readonly StatusReason ValidationFailure = new("VALIDATION_FAILURE");

    public static readonly StatusReason InternalFailure = new("INTERNAL_FAILURE");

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
