using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DataTablesValuesListRequest
{
    /// <summary>
    /// Optional list of specific record IDs to retrieve values for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecordIds")]
    public IReadOnlyList<string>? RecordIds { get; init; }

    /// <summary>
    /// Optional filter to retrieve values for records matching specific primary attribute criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryAttributeValues")]
    public IReadOnlyList<PrimaryAttributeValueFilter>? PrimaryAttributeValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataTablesValuesListRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecordIds.ValueEquals(other.RecordIds)
            && PrimaryAttributeValues.ValueEquals(other.PrimaryAttributeValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecordIds);
        hash.AddValue(PrimaryAttributeValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
