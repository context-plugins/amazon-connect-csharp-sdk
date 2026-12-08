using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record BatchGetCaseRuleResponse
{
    /// <summary>
    /// A list of detailed case rule information.
    /// </summary>
    [JsonPropertyName("caseRules")]
    public required IReadOnlyList<GetCaseRuleResponse> CaseRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of case rule errors.
    /// </summary>
    [JsonPropertyName("errors")]
    public required IReadOnlyList<CaseRuleError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of unprocessed case rule identifiers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unprocessedCaseRules")]
    public IReadOnlyList<string>? UnprocessedCaseRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetCaseRuleResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CaseRules.ValueEquals(other.CaseRules)
            && Errors.ValueEquals(other.Errors)
            && UnprocessedCaseRules.ValueEquals(other.UnprocessedCaseRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CaseRules);
        hash.AddValue(Errors);
        hash.AddValue(UnprocessedCaseRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
