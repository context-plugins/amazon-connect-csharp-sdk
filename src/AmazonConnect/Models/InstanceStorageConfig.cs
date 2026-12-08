using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record InstanceStorageConfig
{
    /// <summary>
    /// The existing association identifier that uniquely identifies the resource type and storage config for the given instance ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationId")]
    public string? AssociationId { get; init; }

    /// <summary>
    /// A valid storage type.
    /// </summary>
    [JsonPropertyName("StorageType")]
    public required StorageTypeAmazonConnectServiceOperationsApi StorageType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Config")]
    public S3Config? S3Config { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisVideoStreamConfig")]
    public KinesisVideoStreamConfig? KinesisVideoStreamConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisStreamConfig")]
    public KinesisStreamConfig? KinesisStreamConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisFirehoseConfig")]
    public KinesisFirehoseConfig? KinesisFirehoseConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
