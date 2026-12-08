using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record WorkspacesMediaRequest
{
    /// <summary>
    /// The type of media. Valid values are: IMAGE_LOGO_FAVICON and IMAGE_LOGO_HORIZONTAL.
    /// </summary>
    [JsonPropertyName("MediaType")]
    public required MediaTypeWorkspacesMediaRequest MediaType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The media source. Can be an S3 presigned URL or a base64-encoded string.
    /// </summary>
    [JsonPropertyName("MediaSource")]
    public required string MediaSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
