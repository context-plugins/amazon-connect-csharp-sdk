using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CommentUpdateContent
{
    /// <summary>
    /// Updated text in the body of a Comment on a case.
    /// </summary>
    [JsonPropertyName("body")]
    public required string Body
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of the text in the box of a Comment on a case.
    /// </summary>
    [JsonPropertyName("contentType")]
    public required string ContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
