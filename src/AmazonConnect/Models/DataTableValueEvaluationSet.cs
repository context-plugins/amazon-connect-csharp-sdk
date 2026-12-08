using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DataTableValueEvaluationSet
{
    /// <summary>
    /// The set's primary values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryValues")]
    public IReadOnlyList<PrimaryValue>? PrimaryValues { get; init; }

    /// <summary>
    /// The set's attribute names.
    /// </summary>
    [JsonPropertyName("AttributeNames")]
    public required IReadOnlyList<string> AttributeNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataTableValueEvaluationSet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrimaryValues.ValueEquals(other.PrimaryValues)
            && AttributeNames.ValueEquals(other.AttributeNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrimaryValues);
        hash.AddValue(AttributeNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
