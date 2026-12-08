using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsCalculatedAttributesBatchGetForProfilesRequest
{
    /// <summary>
    /// List of unique identifiers for customer profiles to retrieve.
    /// </summary>
    [JsonPropertyName("ProfileIds")]
    public required IReadOnlyList<string> ProfileIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConditionOverrides")]
    public ConditionOverrides? ConditionOverrides { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainsCalculatedAttributesBatchGetForProfilesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProfileIds.ValueEquals(other.ProfileIds)
            && ConditionOverrides.ValueEquals(other.ConditionOverrides)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProfileIds);
        hash.AddValue(ConditionOverrides);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
