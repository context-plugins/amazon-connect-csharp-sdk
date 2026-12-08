using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record SearchContactFlowModulesResponse
{
    /// <summary>
    /// The search criteria to be used to return flow modules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactFlowModules")]
    public IReadOnlyList<ContactFlowModuleAmazonConnectServiceOperationsApi>? ContactFlowModules { get; init; }

    /// <summary>
    /// If there are additional results, this is the token for the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The total number of flows which matched your search query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApproximateTotalCount")]
    public int? ApproximateTotalCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchContactFlowModulesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContactFlowModules.ValueEquals(other.ContactFlowModules)
            && NextToken.ValueEquals(other.NextToken)
            && ApproximateTotalCount.ValueEquals(other.ApproximateTotalCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContactFlowModules);
        hash.AddValue(NextToken);
        hash.AddValue(ApproximateTotalCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
