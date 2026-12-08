using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record StartContactStreamingResponse
{
    /// <summary>
    /// The identifier of the streaming configuration enabled.
    /// </summary>
    [JsonPropertyName("StreamingId")]
    public required string StreamingId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
