using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsProfilesObjectsMergeRequest
{
    /// <summary>
    /// The identifier of the profile to be taken.
    /// </summary>
    [JsonPropertyName("MainProfileId")]
    public required string MainProfileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the profile to be merged into MainProfileId.
    /// </summary>
    [JsonPropertyName("ProfileIdsToBeMerged")]
    public required IReadOnlyList<string> ProfileIdsToBeMerged
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldSourceProfileIds")]
    public FieldSourceProfileIds? FieldSourceProfileIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainsProfilesObjectsMergeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MainProfileId.ValueEquals(other.MainProfileId)
            && ProfileIdsToBeMerged.ValueEquals(other.ProfileIdsToBeMerged)
            && FieldSourceProfileIds.ValueEquals(other.FieldSourceProfileIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MainProfileId);
        hash.AddValue(ProfileIdsToBeMerged);
        hash.AddValue(FieldSourceProfileIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
