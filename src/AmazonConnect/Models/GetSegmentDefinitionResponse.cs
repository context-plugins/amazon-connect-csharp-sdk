using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetSegmentDefinitionResponse
{
    /// <summary>
    /// The name of the segment definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentDefinitionName")]
    public string? SegmentDefinitionName { get; init; }

    /// <summary>
    /// The display name of the segment definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// The description of the segment definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentGroups")]
    public SegmentGroup? SegmentGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentSort")]
    public SegmentSort? SegmentSort { get; init; }

    /// <summary>
    /// The arn of the segment definition.
    /// </summary>
    [JsonPropertyName("SegmentDefinitionArn")]
    public required string SegmentDefinitionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the segment definition was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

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

    /// <summary>
    /// The segment SQL query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentSqlQuery")]
    public string? SegmentSqlQuery { get; init; }

    /// <summary>
    /// The segment type. Classic : Segments created using traditional SegmentGroup structure Enhanced : Segments created using SQL queries
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentType")]
    public SegmentTypeAmazonConnectServiceSegmentDefinitionsApi? SegmentType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetSegmentDefinitionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SegmentDefinitionName.ValueEquals(other.SegmentDefinitionName)
            && DisplayName.ValueEquals(other.DisplayName)
            && Description.ValueEquals(other.Description)
            && SegmentGroups.ValueEquals(other.SegmentGroups)
            && SegmentSort.ValueEquals(other.SegmentSort)
            && SegmentDefinitionArn.ValueEquals(other.SegmentDefinitionArn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Tags.ValueEquals(other.Tags)
            && SegmentSqlQuery.ValueEquals(other.SegmentSqlQuery)
            && SegmentType.ValueEquals(other.SegmentType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SegmentDefinitionName);
        hash.AddValue(DisplayName);
        hash.AddValue(Description);
        hash.AddValue(SegmentGroups);
        hash.AddValue(SegmentSort);
        hash.AddValue(SegmentDefinitionArn);
        hash.AddValue(CreatedAt);
        hash.AddValue(Tags);
        hash.AddValue(SegmentSqlQuery);
        hash.AddValue(SegmentType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
