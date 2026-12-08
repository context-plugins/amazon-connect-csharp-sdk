using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RealTimeContactAnalysisSegmentTranscript
{
    /// <summary>
    /// The identifier of the transcript.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the participant.
    /// </summary>
    [JsonPropertyName("ParticipantId")]
    public required string ParticipantId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The role of the participant. For example, is it a customer, agent, or system.
    /// </summary>
    [JsonPropertyName("ParticipantRole")]
    public required ParticipantRoleSystem ParticipantRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display name of the participant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// The content of the transcript. Can be redacted.
    /// </summary>
    [JsonPropertyName("Content")]
    public required string Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of content of the item. For example, text/plain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentType")]
    public string? ContentType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("Time")]
    public required RealTimeContactAnalysisTimeData Time
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Redaction")]
    public RealTimeContactAnalysisTranscriptItemRedaction? Redaction { get; init; }

    /// <summary>
    /// The sentiment detected for this piece of transcript.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sentiment")]
    public Sentiment? Sentiment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
