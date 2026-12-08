using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ListProfileObjectTypeItem
{
    /// <summary>
    /// The name of the profile object type.
    /// </summary>
    [JsonPropertyName("ObjectTypeName")]
    public required string ObjectTypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Description of the profile object type.
    /// </summary>
    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the domain was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the profile object type was most recently edited.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The amount of profile object max count assigned to the object type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxProfileObjectCount")]
    public int? MaxProfileObjectCount { get; init; }

    /// <summary>
    /// The amount of provisioned profile object max count available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxAvailableProfileObjectCount")]
    public int? MaxAvailableProfileObjectCount { get; init; }

    /// <summary>
    /// An integer that determines the priority of this object type when data from multiple sources is ingested. Lower values take priority. Object types without a specified source priority default to the lowest priority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePriority")]
    public int? SourcePriority { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource.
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

    public virtual bool Equals(ListProfileObjectTypeItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ObjectTypeName.ValueEquals(other.ObjectTypeName)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && MaxProfileObjectCount.ValueEquals(other.MaxProfileObjectCount)
            && MaxAvailableProfileObjectCount.ValueEquals(other.MaxAvailableProfileObjectCount)
            && SourcePriority.ValueEquals(other.SourcePriority)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ObjectTypeName);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(MaxProfileObjectCount);
        hash.AddValue(MaxAvailableProfileObjectCount);
        hash.AddValue(SourcePriority);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
