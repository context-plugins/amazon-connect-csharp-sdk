using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetMergeCasesStatusResponse
{
    /// <summary>
    /// The merge status of the case.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the primary case of the merge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primaryCaseId")]
    public string? PrimaryCaseId { get; init; }

    /// <summary>
    /// The unique identifiers of the secondary cases of the merge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secondaryCaseIds")]
    public IReadOnlyList<string>? SecondaryCaseIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetMergeCasesStatusResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && PrimaryCaseId.ValueEquals(other.PrimaryCaseId)
            && SecondaryCaseIds.ValueEquals(other.SecondaryCaseIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(PrimaryCaseId);
        hash.AddValue(SecondaryCaseIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
