using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RecordingInfo
{
    /// <summary>
    /// Where the recording/transcript is stored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public StorageType? StorageType { get; init; }

    /// <summary>
    /// The location, in Amazon S3, for the recording/transcript.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public string? Location { get; init; }

    /// <summary>
    /// Information about the media stream used during the conversation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaStreamType")]
    public MediaStreamType? MediaStreamType { get; init; }

    /// <summary>
    /// Information about the conversation participant, whether they are an agent or contact. The participant types are as follows: All Manager Agent Customer Thirdparty Supervisor
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParticipantType")]
    public ParticipantTypeRecordingInfo? ParticipantType { get; init; }

    /// <summary>
    /// The number that identifies the Kinesis Video Streams fragment where the customer audio stream started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FragmentStartNumber")]
    public string? FragmentStartNumber { get; init; }

    /// <summary>
    /// The number that identifies the Kinesis Video Streams fragment where the customer audio stream stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FragmentStopNumber")]
    public string? FragmentStopNumber { get; init; }

    /// <summary>
    /// When the conversation of the last leg of the recording started in UTC time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTimestamp")]
    public DateTimeOffset? StartTimestamp { get; init; }

    /// <summary>
    /// When the conversation of the last leg of recording stopped in UTC time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StopTimestamp")]
    public DateTimeOffset? StopTimestamp { get; init; }

    /// <summary>
    /// The status of the recording/transcript.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusRecordingInfo? Status { get; init; }

    /// <summary>
    /// If the recording/transcript was deleted, this is the reason entered for the deletion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionReason")]
    public string? DeletionReason { get; init; }

    /// <summary>
    /// The location, in Amazon S3, for the unprocessed transcript if any media processing was performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnprocessedTranscriptLocation")]
    public string? UnprocessedTranscriptLocation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
