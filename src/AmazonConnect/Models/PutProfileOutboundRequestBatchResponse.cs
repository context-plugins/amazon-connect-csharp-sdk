using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record PutProfileOutboundRequestBatchResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successfulRequests")]
    public IReadOnlyList<SuccessfulProfileOutboundRequest>? SuccessfulRequests { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedRequests")]
    public IReadOnlyList<FailedProfileOutboundRequest>? FailedRequests { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutProfileOutboundRequestBatchResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulRequests.ValueEquals(other.SuccessfulRequests)
            && FailedRequests.ValueEquals(other.FailedRequests)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulRequests);
        hash.AddValue(FailedRequests);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
