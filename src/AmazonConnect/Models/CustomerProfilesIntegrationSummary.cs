using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CustomerProfilesIntegrationSummary
{
    [JsonPropertyName("domainArn")]
    public required string DomainArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("objectTypeNames")]
    public required IReadOnlyDictionary<string, string> ObjectTypeNames
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomerProfilesIntegrationSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainArn.ValueEquals(other.DomainArn)
            && ObjectTypeNames.ValueEquals(other.ObjectTypeNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainArn);
        hash.AddValue(ObjectTypeNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
