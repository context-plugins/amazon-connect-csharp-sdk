using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ContactLensTranscript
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
    /// The identifier of the participant. Valid values are CUSTOMER or AGENT.
    /// </summary>
    [JsonPropertyName("ParticipantId")]
    public required string ParticipantId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The role of participant. For example, is it a customer, agent, or system.
    /// </summary>
    [JsonPropertyName("ParticipantRole")]
    public required string ParticipantRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The content of the transcript.
    /// </summary>
    [JsonPropertyName("Content")]
    public required string Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The beginning offset in the contact for this transcript.
    /// </summary>
    [JsonPropertyName("BeginOffsetMillis")]
    public required int BeginOffsetMillis { get; init; }

    /// <summary>
    /// The end offset in the contact for this transcript.
    /// </summary>
    [JsonPropertyName("EndOffsetMillis")]
    public required int EndOffsetMillis { get; init; }

    /// <summary>
    /// The sentiment detected for this piece of transcript.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sentiment")]
    public Sentiment? Sentiment { get; init; }

    /// <summary>
    /// List of positions where issues were detected on the transcript.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IssuesDetected")]
    public IReadOnlyList<IssueDetected>? IssuesDetected { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactLensTranscript? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ParticipantId.ValueEquals(other.ParticipantId)
            && ParticipantRole.ValueEquals(other.ParticipantRole)
            && Content.ValueEquals(other.Content)
            && BeginOffsetMillis.ValueEquals(other.BeginOffsetMillis)
            && EndOffsetMillis.ValueEquals(other.EndOffsetMillis)
            && Sentiment.ValueEquals(other.Sentiment)
            && IssuesDetected.ValueEquals(other.IssuesDetected)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ParticipantId);
        hash.AddValue(ParticipantRole);
        hash.AddValue(Content);
        hash.AddValue(BeginOffsetMillis);
        hash.AddValue(EndOffsetMillis);
        hash.AddValue(Sentiment);
        hash.AddValue(IssuesDetected);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
