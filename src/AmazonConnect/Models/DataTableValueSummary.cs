using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record DataTableValueSummary
{
    /// <summary>
    /// The summary's record ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecordId")]
    public string? RecordId { get; init; }

    /// <summary>
    /// The summary's attribute ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeId")]
    public string? AttributeId { get; init; }

    /// <summary>
    /// The summary's primary values.
    /// </summary>
    [JsonPropertyName("PrimaryValues")]
    public required IReadOnlyList<PrimaryValueResponse> PrimaryValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The summary's attribute name.
    /// </summary>
    [JsonPropertyName("AttributeName")]
    public required string AttributeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The summary's value type.
    /// </summary>
    [JsonPropertyName("ValueType")]
    public required ValueTypeDataTableValueSummary ValueType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The summary's value.
    /// </summary>
    [JsonPropertyName("Value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LockVersion")]
    public DataTableLockVersion? LockVersion { get; init; }

    /// <summary>
    /// The summary's last modified time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// The summary's last modified region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedRegion")]
    public string? LastModifiedRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataTableValueSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecordId.ValueEquals(other.RecordId)
            && AttributeId.ValueEquals(other.AttributeId)
            && PrimaryValues.ValueEquals(other.PrimaryValues)
            && AttributeName.ValueEquals(other.AttributeName)
            && ValueType.ValueEquals(other.ValueType)
            && Value.ValueEquals(other.Value)
            && LockVersion.ValueEquals(other.LockVersion)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecordId);
        hash.AddValue(AttributeId);
        hash.AddValue(PrimaryValues);
        hash.AddValue(AttributeName);
        hash.AddValue(ValueType);
        hash.AddValue(Value);
        hash.AddValue(LockVersion);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedRegion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
