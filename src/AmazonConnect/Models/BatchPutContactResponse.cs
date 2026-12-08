using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record BatchPutContactResponse
{
    /// <summary>
    /// List of requests for which contact was successfully created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessfulRequestList")]
    public IReadOnlyList<SuccessfulRequest>? SuccessfulRequestList { get; init; }

    /// <summary>
    /// List of requests for which contact creation failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedRequestList")]
    public IReadOnlyList<FailedRequest>? FailedRequestList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchPutContactResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulRequestList.ValueEquals(other.SuccessfulRequestList)
            && FailedRequestList.ValueEquals(other.FailedRequestList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulRequestList);
        hash.AddValue(FailedRequestList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
