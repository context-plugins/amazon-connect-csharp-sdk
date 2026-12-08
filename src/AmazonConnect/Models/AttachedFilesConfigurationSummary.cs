using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AttachedFilesConfigurationSummary
{
    /// <summary>
    /// The identifier of the Connect Customer instance.
    /// </summary>
    [JsonPropertyName("InstanceId")]
    public required string InstanceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scope of the attachment. Valid values are EMAIL, CHAT, CASE, and TASK.
    /// </summary>
    [JsonPropertyName("AttachmentScope")]
    public required AttachmentScope AttachmentScope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumSizeLimitInBytes")]
    public int? MaximumSizeLimitInBytes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtensionConfiguration")]
    public ExtensionConfiguration? ExtensionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
