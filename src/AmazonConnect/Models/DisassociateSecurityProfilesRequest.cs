using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record DisassociateSecurityProfilesRequest
{
    /// <summary>
    /// List of Security Profile Object.
    /// </summary>
    [JsonPropertyName("SecurityProfiles")]
    public required IReadOnlyList<SecurityProfileItem> SecurityProfiles
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Only supported type is AI_AGENT.
    /// </summary>
    [JsonPropertyName("EntityType")]
    public required EntityTypeUser EntityType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN of a Q in Connect AI Agent.
    /// </summary>
    [JsonPropertyName("EntityArn")]
    public required string EntityArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DisassociateSecurityProfilesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityProfiles.ValueEquals(other.SecurityProfiles)
            && EntityType.ValueEquals(other.EntityType)
            && EntityArn.ValueEquals(other.EntityArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityProfiles);
        hash.AddValue(EntityType);
        hash.AddValue(EntityArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
