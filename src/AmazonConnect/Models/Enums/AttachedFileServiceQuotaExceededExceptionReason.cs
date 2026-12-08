using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Total file size of all files or total number of files exceeds the service quota
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttachedFileServiceQuotaExceededExceptionReason>))]
public sealed class AttachedFileServiceQuotaExceededExceptionReason : OpenStringEnum<AttachedFileServiceQuotaExceededExceptionReason>
{
    private AttachedFileServiceQuotaExceededExceptionReason(string value) : base(value)
    {
    }

    public static readonly AttachedFileServiceQuotaExceededExceptionReason TotalFileSizeExceeded = new(
        "TOTAL_FILE_SIZE_EXCEEDED");

    public static readonly AttachedFileServiceQuotaExceededExceptionReason TotalFileCountExceeded = new(
        "TOTAL_FILE_COUNT_EXCEEDED");

    public TResult Match<TResult>(Func<TResult> onTotalFileSizeExceeded,
        Func<TResult> onTotalFileCountExceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TotalFileSizeExceeded => onTotalFileSizeExceeded(),
            _ when this == TotalFileCountExceeded => onTotalFileCountExceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onTotalFileSizeExceeded, Action onTotalFileCountExceeded, Action<string> otherwise)
    {
        if (this == TotalFileSizeExceeded) onTotalFileSizeExceeded();
        else if (this == TotalFileCountExceeded) onTotalFileCountExceeded();
        else otherwise(Value);
    }
}
