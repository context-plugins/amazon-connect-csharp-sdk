using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetFieldResponse
{
    /// <summary>
    /// Unique identifier of the field.
    /// </summary>
    [JsonPropertyName("fieldId")]
    public required string FieldId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Name of the field.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the field.
    /// </summary>
    [JsonPropertyName("fieldArn")]
    public required string FieldArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Description of the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Type of the field.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Namespace of the field.
    /// </summary>
    [JsonPropertyName("namespace")]
    public required string Namespace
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

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public FieldAttributes? Attributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetFieldResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FieldId.ValueEquals(other.FieldId)
            && Name.ValueEquals(other.Name)
            && FieldArn.ValueEquals(other.FieldArn)
            && Description.ValueEquals(other.Description)
            && Type.ValueEquals(other.Type)
            && Namespace.ValueEquals(other.Namespace)
            && Tags.ValueEquals(other.Tags)
            && Deleted.ValueEquals(other.Deleted)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && Attributes.ValueEquals(other.Attributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FieldId);
        hash.AddValue(Name);
        hash.AddValue(FieldArn);
        hash.AddValue(Description);
        hash.AddValue(Type);
        hash.AddValue(Namespace);
        hash.AddValue(Tags);
        hash.AddValue(Deleted);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(Attributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
