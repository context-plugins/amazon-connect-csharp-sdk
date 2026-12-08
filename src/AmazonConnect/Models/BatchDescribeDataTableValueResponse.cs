using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record BatchDescribeDataTableValueResponse
{
    /// <summary>
    /// A list of successfully retrieved values with their data, metadata, and lock version information.
    /// </summary>
    [JsonPropertyName("Successful")]
    public required IReadOnlyList<BatchDescribeDataTableValueSuccessResult> Successful
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of values that failed to be retrieved with error messages explaining the failure reason.
    /// </summary>
    [JsonPropertyName("Failed")]
    public required IReadOnlyList<BatchDescribeDataTableValueFailureResult> Failed
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDescribeDataTableValueResponse? other)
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
