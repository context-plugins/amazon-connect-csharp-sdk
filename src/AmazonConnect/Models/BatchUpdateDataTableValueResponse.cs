using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record BatchUpdateDataTableValueResponse
{
    /// <summary>
    /// A list of successfully updated values with their new lock versions and identifiers.
    /// </summary>
    [JsonPropertyName("Successful")]
    public required IReadOnlyList<BatchUpdateDataTableValueSuccessResult> Successful
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of values that failed to be updated with error messages explaining the failure reason.
    /// </summary>
    [JsonPropertyName("Failed")]
    public required IReadOnlyList<BatchUpdateDataTableValueFailureResult> Failed
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchUpdateDataTableValueResponse? other)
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
