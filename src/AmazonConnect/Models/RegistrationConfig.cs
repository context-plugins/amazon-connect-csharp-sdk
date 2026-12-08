using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RegistrationConfig
{
    /// <summary>
    /// The action to take when a fraudster is identified as a duplicate. The default action is SKIP, which skips registering the duplicate fraudster. Setting the value to REGISTER_AS_NEW always registers a new fraudster into the specified domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DuplicateRegistrationAction")]
    public string? DuplicateRegistrationAction { get; init; }

    /// <summary>
    /// The minimum similarity score between the new and old fraudsters in order to consider the new fraudster a duplicate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FraudsterSimilarityThreshold")]
    public int? FraudsterSimilarityThreshold { get; init; }

    /// <summary>
    /// The identifiers of watchlists that a fraudster is registered to. If a watchlist isn't provided, the fraudsters are registered to the default watchlist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WatchlistIds")]
    public IReadOnlyList<string>? WatchlistIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RegistrationConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DuplicateRegistrationAction.ValueEquals(other.DuplicateRegistrationAction)
            && FraudsterSimilarityThreshold.ValueEquals(other.FraudsterSimilarityThreshold)
            && WatchlistIds.ValueEquals(other.WatchlistIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DuplicateRegistrationAction);
        hash.AddValue(FraudsterSimilarityThreshold);
        hash.AddValue(WatchlistIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
