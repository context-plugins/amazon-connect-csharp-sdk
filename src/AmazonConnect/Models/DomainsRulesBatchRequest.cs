using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsRulesBatchRequest
{
    /// <summary>
    /// A list of case rule identifiers.
    /// </summary>
    [JsonPropertyName("caseRules")]
    public required IReadOnlyList<CaseRuleIdentifier> CaseRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainsRulesBatchRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CaseRules.ValueEquals(other.CaseRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CaseRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
