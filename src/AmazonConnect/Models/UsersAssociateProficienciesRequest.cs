using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UsersAssociateProficienciesRequest
{
    /// <summary>
    /// The proficiencies to associate with the user.
    /// </summary>
    [JsonPropertyName("UserProficiencies")]
    public required IReadOnlyList<UserProficiency> UserProficiencies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UsersAssociateProficienciesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserProficiencies.ValueEquals(other.UserProficiencies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserProficiencies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
