using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UpdateRelatedItemResponse
{
    /// <summary>
    /// The unique identifier of the updated related item.
    /// </summary>
    [JsonPropertyName("relatedItemId")]
    public required string RelatedItemId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the updated related item.
    /// </summary>
    [JsonPropertyName("relatedItemArn")]
    public required string RelatedItemArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of the updated related item.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("content")]
    public required RelatedItemContent Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time at which the related item was associated with the case.
    /// </summary>
    [JsonPropertyName("associationTime")]
    public required DateTimeOffset AssociationTime { get; init; }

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
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedUser")]
    public UserUnion? LastUpdatedUser { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public UserUnion? CreatedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateRelatedItemResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RelatedItemId.ValueEquals(other.RelatedItemId)
            && RelatedItemArn.ValueEquals(other.RelatedItemArn)
            && Type.ValueEquals(other.Type)
            && Content.ValueEquals(other.Content)
            && AssociationTime.ValueEquals(other.AssociationTime)
            && Tags.ValueEquals(other.Tags)
            && LastUpdatedUser.ValueEquals(other.LastUpdatedUser)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RelatedItemId);
        hash.AddValue(RelatedItemArn);
        hash.AddValue(Type);
        hash.AddValue(Content);
        hash.AddValue(AssociationTime);
        hash.AddValue(Tags);
        hash.AddValue(LastUpdatedUser);
        hash.AddValue(CreatedBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
