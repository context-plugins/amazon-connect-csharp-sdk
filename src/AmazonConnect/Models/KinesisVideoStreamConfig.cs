using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record KinesisVideoStreamConfig
{
    /// <summary>
    /// The prefix of the video stream.
    /// </summary>
    [JsonPropertyName("Prefix")]
    public required string Prefix
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of hours data is retained in the stream. Kinesis Video Streams retains the data in a data store that is associated with the stream. The default value is 0, indicating that the stream does not persist data.
    /// </summary>
    [JsonPropertyName("RetentionPeriodHours")]
    public required int RetentionPeriodHours { get; init; }

    [JsonPropertyName("EncryptionConfig")]
    public required EncryptionConfig EncryptionConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
