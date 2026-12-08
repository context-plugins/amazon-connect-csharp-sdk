using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record VoiceRecordingConfiguration
{
    /// <summary>
    /// Identifies which track is being recorded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VoiceRecordingTrack")]
    public VoiceRecordingTrack? VoiceRecordingTrack { get; init; }

    /// <summary>
    /// Identifies which IVR track is being recorded. One and only one of the track configurations should be presented in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IvrRecordingTrack")]
    public IvrRecordingTrack? IvrRecordingTrack { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
