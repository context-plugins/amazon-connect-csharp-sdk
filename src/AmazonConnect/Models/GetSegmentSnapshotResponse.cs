using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetSegmentSnapshotResponse
{
    /// <summary>
    /// The unique identifier of the segment snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotId")]
    public required string SnapshotId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the asynchronous job for exporting the segment snapshot.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusGetSegmentSnapshotResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status message of the asynchronous job for exporting the segment snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The format in which the segment will be exported.
    /// </summary>
    [JsonPropertyName("DataFormat")]
    public required DataFormat DataFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key used to encrypt the exported segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionKey")]
    public string? EncryptionKey { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that allows Customer Profiles service principal to assume the role for conducting KMS and S3 operations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The destination to which the segment will be exported. This field must be provided if the request is not submitted from the Connect Customer Admin Website.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationUri")]
    public string? DestinationUri { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
