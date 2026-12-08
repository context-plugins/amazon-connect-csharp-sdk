using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record KinesisStreamConfig
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the data stream.
    /// </summary>
    [JsonPropertyName("StreamArn")]
    public required string StreamArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
