using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Reason why the StartAttachedFiledUpload request was invalid.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttachedFileInvalidRequestExceptionReason>))]
public sealed class AttachedFileInvalidRequestExceptionReason : OpenStringEnum<AttachedFileInvalidRequestExceptionReason>
{
    private AttachedFileInvalidRequestExceptionReason(string value) : base(value)
    {
    }

    public static readonly AttachedFileInvalidRequestExceptionReason InvalidFileSize = new("INVALID_FILE_SIZE");

    public static readonly AttachedFileInvalidRequestExceptionReason InvalidFileType = new("INVALID_FILE_TYPE");

    public static readonly AttachedFileInvalidRequestExceptionReason InvalidFileName = new("INVALID_FILE_NAME");

    public TResult Match<TResult>(Func<TResult> onInvalidFileSize,
        Func<TResult> onInvalidFileType,
        Func<TResult> onInvalidFileName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidFileSize => onInvalidFileSize(),
            _ when this == InvalidFileType => onInvalidFileType(),
            _ when this == InvalidFileName => onInvalidFileName(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidFileSize,
        Action onInvalidFileType,
        Action onInvalidFileName,
        Action<string> otherwise)
    {
        if (this == InvalidFileSize) onInvalidFileSize();
        else if (this == InvalidFileType) onInvalidFileType();
        else if (this == InvalidFileName) onInvalidFileName();
        else otherwise(Value);
    }
}
