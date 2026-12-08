using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record Meeting
{
    /// <summary>
    /// The Amazon Web Services Region in which you create the meeting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaRegion")]
    public string? MediaRegion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaPlacement")]
    public MediaPlacement? MediaPlacement { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MeetingFeatures")]
    public MeetingFeaturesConfiguration? MeetingFeatures { get; init; }

    /// <summary>
    /// The Amazon Chime SDK meeting ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MeetingId")]
    public string? MeetingId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
