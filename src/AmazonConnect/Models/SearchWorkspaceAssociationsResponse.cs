using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record SearchWorkspaceAssociationsResponse
{
    /// <summary>
    /// If there are additional results, this is the token for the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// A list of workspace associations that match the search criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkspaceAssociations")]
    public IReadOnlyList<WorkspaceAssociationSearchSummary>? WorkspaceAssociations { get; init; }

    /// <summary>
    /// The approximate total number of workspace associations that match the search criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApproximateTotalCount")]
    public int? ApproximateTotalCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchWorkspaceAssociationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && WorkspaceAssociations.ValueEquals(other.WorkspaceAssociations)
            && ApproximateTotalCount.ValueEquals(other.ApproximateTotalCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(WorkspaceAssociations);
        hash.AddValue(ApproximateTotalCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
