using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AuthScope
{
    /// <summary>
    /// The list of security profile identifiers to scope the session to. Maximum of 10 security profiles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityProfileIds")]
    public IReadOnlyList<string>? SecurityProfileIds { get; init; }

    /// <summary>
    /// The type of entity to scope the session to.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("EntityType")]
    public string EntityType { get; private init; } = "CUSTOMER_PROFILE";

    /// <summary>
    /// The identifier of the entity to scope the session to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntityId")]
    public string? EntityId { get; init; }

    /// <summary>
    /// The name of the Customer Profiles domain to scope the session to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainName")]
    public string? DomainName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthScope? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityProfileIds.ValueEquals(other.SecurityProfileIds)
            && EntityType.ValueEquals(other.EntityType)
            && EntityId.ValueEquals(other.EntityId)
            && DomainName.ValueEquals(other.DomainName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityProfileIds);
        hash.AddValue(EntityType);
        hash.AddValue(EntityId);
        hash.AddValue(DomainName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
