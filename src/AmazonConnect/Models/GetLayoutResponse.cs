using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetLayoutResponse
{
    /// <summary>
    /// The unique identifier of the layout.
    /// </summary>
    [JsonPropertyName("layoutId")]
    public required string LayoutId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the newly created layout.
    /// </summary>
    [JsonPropertyName("layoutArn")]
    public required string LayoutArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the layout. It must be unique.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("content")]
    public required LayoutContent Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map of key-value pairs that represent tags on a resource. Tags are used to organize, track, or control access for this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Denotes whether or not the resource has been deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleted")]
    public bool? Deleted { get; init; }

    /// <summary>
    /// Timestamp at which the resource was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdTime")]
    public DateTimeOffset? CreatedTime { get; init; }

    /// <summary>
    /// Timestamp at which the resource was created or last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetLayoutResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LayoutId.ValueEquals(other.LayoutId)
            && LayoutArn.ValueEquals(other.LayoutArn)
            && Name.ValueEquals(other.Name)
            && Content.ValueEquals(other.Content)
            && Tags.ValueEquals(other.Tags)
            && Deleted.ValueEquals(other.Deleted)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LayoutId);
        hash.AddValue(LayoutArn);
        hash.AddValue(Name);
        hash.AddValue(Content);
        hash.AddValue(Tags);
        hash.AddValue(Deleted);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
