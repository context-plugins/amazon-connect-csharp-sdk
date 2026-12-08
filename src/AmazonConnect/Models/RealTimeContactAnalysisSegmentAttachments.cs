using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RealTimeContactAnalysisSegmentAttachments
{
    /// <summary>
    /// The identifier of the segment.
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
    /// The display name of the participant. Can be redacted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// List of objects describing an individual attachment.
    /// </summary>
    [JsonPropertyName("Attachments")]
    public required IReadOnlyList<RealTimeContactAnalysisAttachment> Attachments
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("Time")]
    public required RealTimeContactAnalysisTimeData Time
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RealTimeContactAnalysisSegmentAttachments? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ParticipantId.ValueEquals(other.ParticipantId)
            && ParticipantRole.ValueEquals(other.ParticipantRole)
            && DisplayName.ValueEquals(other.DisplayName)
            && Attachments.ValueEquals(other.Attachments)
            && Time.ValueEquals(other.Time)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ParticipantId);
        hash.AddValue(ParticipantRole);
        hash.AddValue(DisplayName);
        hash.AddValue(Attachments);
        hash.AddValue(Time);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
