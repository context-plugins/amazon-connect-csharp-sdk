using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record FraudsterSummary
{
    /// <summary>
    /// The identifier of the domain that contains the fraudster summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainId")]
    public string? DomainId { get; init; }

    /// <summary>
    /// The service-generated identifier for the fraudster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GeneratedFraudsterId")]
    public string? GeneratedFraudsterId { get; init; }

    /// <summary>
    /// The timestamp of when the fraudster summary was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The identifier of the watchlists the fraudster is a part of.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WatchlistIds")]
    public IReadOnlyList<string>? WatchlistIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FraudsterSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainId.ValueEquals(other.DomainId)
            && GeneratedFraudsterId.ValueEquals(other.GeneratedFraudsterId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && WatchlistIds.ValueEquals(other.WatchlistIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainId);
        hash.AddValue(GeneratedFraudsterId);
        hash.AddValue(CreatedAt);
        hash.AddValue(WatchlistIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
