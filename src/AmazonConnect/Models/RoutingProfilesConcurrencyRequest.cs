using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RoutingProfilesConcurrencyRequest
{
    /// <summary>
    /// The channels that agents can handle in the Contact Control Panel (CCP).
    /// </summary>
    [JsonPropertyName("MediaConcurrencies")]
    public required IReadOnlyList<MediaConcurrency> MediaConcurrencies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RoutingProfilesConcurrencyRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MediaConcurrencies.ValueEquals(other.MediaConcurrencies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MediaConcurrencies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
