using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UpdateEventTriggerResponse
{
    /// <summary>
    /// The unique name of the event trigger.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventTriggerName")]
    public string? EventTriggerName { get; init; }

    /// <summary>
    /// The unique name of the object type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObjectTypeName")]
    public string? ObjectTypeName { get; init; }

    /// <summary>
    /// The description of the event trigger.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of conditions that determine when an event should trigger the destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventTriggerConditions")]
    public IReadOnlyList<EventTriggerCondition>? EventTriggerConditions { get; init; }

    /// <summary>
    /// The destination is triggered only for profiles that meet the criteria of a segment definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentFilter")]
    public string? SegmentFilter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventTriggerLimits")]
    public EventTriggerLimits? EventTriggerLimits { get; init; }

    /// <summary>
    /// The timestamp of when the event trigger was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the event trigger was most recently updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// An array of key-value pairs to apply to this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateEventTriggerResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventTriggerName.ValueEquals(other.EventTriggerName)
            && ObjectTypeName.ValueEquals(other.ObjectTypeName)
            && Description.ValueEquals(other.Description)
            && EventTriggerConditions.ValueEquals(other.EventTriggerConditions)
            && SegmentFilter.ValueEquals(other.SegmentFilter)
            && EventTriggerLimits.ValueEquals(other.EventTriggerLimits)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventTriggerName);
        hash.AddValue(ObjectTypeName);
        hash.AddValue(Description);
        hash.AddValue(EventTriggerConditions);
        hash.AddValue(SegmentFilter);
        hash.AddValue(EventTriggerLimits);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
