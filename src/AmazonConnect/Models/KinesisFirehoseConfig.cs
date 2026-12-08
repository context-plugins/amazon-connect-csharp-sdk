using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record KinesisFirehoseConfig
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the delivery stream.
    /// </summary>
    [JsonPropertyName("FirehoseArn")]
    public required string FirehoseArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
