using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AssociatedSegment
{
    /// <summary>
    /// The unique name of the segment definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentName")]
    public string? SegmentName { get; init; }

    /// <summary>
    /// The subscription status of the segment. The following are valid values: STARTING: The segment is being prepared to publish membership events. RUNNING: The segment is actively publishing membership events to the stream. STOPPED: The segment has stopped publishing membership events. FAILED: The segment failed to publish membership events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonConnectServiceSegmentStreamsApi? Status { get; init; }

    /// <summary>
    /// An optional message providing context, such as a failure reason.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
