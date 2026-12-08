using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsCasesRequestUpdateCase
{
    /// <summary>
    /// An array of objects with fieldId (matching ListFields/DescribeField) and value union data, structured identical to CreateCase.
    /// </summary>
    [JsonPropertyName("fields")]
    public required IReadOnlyList<CasesFieldValue> Fields
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("performedBy")]
    public UserUnion? PerformedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainsCasesRequestUpdateCase? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Fields.ValueEquals(other.Fields)
            && PerformedBy.ValueEquals(other.PerformedBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Fields);
        hash.AddValue(PerformedBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
