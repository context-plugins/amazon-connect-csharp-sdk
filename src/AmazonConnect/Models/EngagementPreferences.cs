using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EngagementPreferences
{
    /// <summary>
    /// A list of phone-related contact preferences
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phone")]
    public IReadOnlyList<ContactPreference>? Phone { get; init; }

    /// <summary>
    /// A list of email-related contact preferences
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Email")]
    public IReadOnlyList<ContactPreference>? Email { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EngagementPreferences? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Phone.ValueEquals(other.Phone)
            && Email.ValueEquals(other.Email)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Phone);
        hash.AddValue(Email);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
