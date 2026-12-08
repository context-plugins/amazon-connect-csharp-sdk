using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AuditEvent
{
    /// <summary>
    /// Unique identifier of a case audit history event.
    /// </summary>
    [JsonPropertyName("eventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of audit history event. Valid Values: Case.Created | Case.Updated | RelatedItem.Created | RelatedItem.Updated | RelatedItem.Deleted | Case.Merged Case.Merged summarizes a merge on each of the two cases that took part in it.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Type of the related item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relatedItemType")]
    public string? RelatedItemType { get; init; }

    /// <summary>
    /// Time at which an Audit History event took place.
    /// </summary>
    [JsonPropertyName("performedTime")]
    public required DateTimeOffset PerformedTime { get; init; }

    /// <summary>
    /// A list of Case Audit History event fields.
    /// </summary>
    [JsonPropertyName("fields")]
    public required IReadOnlyList<AuditEventField> Fields
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("performedBy")]
    public AuditEventPerformedBy? PerformedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergeMetadata")]
    public AuditMergeMetadata? MergeMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuditEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventId.ValueEquals(other.EventId)
            && Type.ValueEquals(other.Type)
            && RelatedItemType.ValueEquals(other.RelatedItemType)
            && PerformedTime.ValueEquals(other.PerformedTime)
            && Fields.ValueEquals(other.Fields)
            && PerformedBy.ValueEquals(other.PerformedBy)
            && MergeMetadata.ValueEquals(other.MergeMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventId);
        hash.AddValue(Type);
        hash.AddValue(RelatedItemType);
        hash.AddValue(PerformedTime);
        hash.AddValue(Fields);
        hash.AddValue(PerformedBy);
        hash.AddValue(MergeMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
