using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ParticipantTimerValue
{
    /// <summary>
    /// The timer action. Currently only one value is allowed: Unset. It deletes a timer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParticipantTimerAction")]
    public ParticipantTimerAction? ParticipantTimerAction { get; init; }

    /// <summary>
    /// The duration of a timer, in minutes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParticipantTimerDurationInMinutes")]
    public int? ParticipantTimerDurationInMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
