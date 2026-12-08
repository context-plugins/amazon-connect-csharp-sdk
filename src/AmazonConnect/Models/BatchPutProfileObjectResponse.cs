using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record BatchPutProfileObjectResponse
{
    /// <summary>
    /// A list of items that were successfully added to the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Successful")]
    public IReadOnlyList<BatchPutProfileObjectResponseItem>? Successful { get; init; }

    /// <summary>
    /// A list of items that failed to be added to the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Failed")]
    public IReadOnlyList<BatchPutProfileObjectErrorItem>? Failed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchPutProfileObjectResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Successful.ValueEquals(other.Successful)
            && Failed.ValueEquals(other.Failed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Successful);
        hash.AddValue(Failed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
