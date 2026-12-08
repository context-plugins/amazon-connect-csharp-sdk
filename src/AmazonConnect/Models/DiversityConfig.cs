using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DiversityConfig
{
    /// <summary>
    /// A list of up to two diversity columns. Each column defines a cap on the number or percentage of recommended items that share the same value for that column.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiversityColumns")]
    public IReadOnlyList<DiversityColumn>? DiversityColumns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DiversityConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DiversityColumns.ValueEquals(other.DiversityColumns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DiversityColumns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
