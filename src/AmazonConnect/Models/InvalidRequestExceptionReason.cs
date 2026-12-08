using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record InvalidRequestExceptionReason
{
    /// <summary>
    /// Reason why the StartAttachedFiledUpload request was invalid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachedFileInvalidRequestExceptionReason")]
    public AttachedFileInvalidRequestExceptionReason? AttachedFileInvalidRequestExceptionReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
