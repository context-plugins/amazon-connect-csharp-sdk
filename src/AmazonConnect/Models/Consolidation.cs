using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record Consolidation
{
    /// <summary>
    /// A list of matching criteria.
    /// </summary>
    [JsonPropertyName("MatchingAttributesList")]
    public required IReadOnlyList<IReadOnlyList<string>> MatchingAttributesList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Consolidation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MatchingAttributesList.ValueEquals(other.MatchingAttributesList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MatchingAttributesList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
