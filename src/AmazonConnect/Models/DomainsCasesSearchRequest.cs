using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsCasesSearchRequest
{
    /// <summary>
    /// The maximum number of cases to return. When no value is provided, 25 is the default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// A word or phrase used to perform a quick search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("searchTerm")]
    public string? SearchTerm { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public CaseFilter? Filter { get; init; }

    /// <summary>
    /// A list of sorts where each sort specifies a field and their sort order to be applied to the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sorts")]
    public IReadOnlyList<CasesSort>? Sorts { get; init; }

    /// <summary>
    /// The list of field identifiers to be returned as part of the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fields")]
    public IReadOnlyList<FieldIdentifier>? Fields { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainsCasesSearchRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MaxResults.ValueEquals(other.MaxResults)
            && NextToken.ValueEquals(other.NextToken)
            && SearchTerm.ValueEquals(other.SearchTerm)
            && Filter.ValueEquals(other.Filter)
            && Sorts.ValueEquals(other.Sorts)
            && Fields.ValueEquals(other.Fields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MaxResults);
        hash.AddValue(NextToken);
        hash.AddValue(SearchTerm);
        hash.AddValue(Filter);
        hash.AddValue(Sorts);
        hash.AddValue(Fields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
