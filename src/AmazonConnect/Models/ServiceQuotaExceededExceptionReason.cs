using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ServiceQuotaExceededExceptionReason
{
    /// <summary>
    /// Total file size of all files or total number of files exceeds the service quota
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachedFileServiceQuotaExceededExceptionReason")]
    public AttachedFileServiceQuotaExceededExceptionReason? AttachedFileServiceQuotaExceededExceptionReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
