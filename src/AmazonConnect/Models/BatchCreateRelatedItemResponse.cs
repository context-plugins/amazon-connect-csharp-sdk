using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record BatchCreateRelatedItemResponse
{
    /// <summary>
    /// The list of related items that were successfully created and associated with their cases.
    /// </summary>
    [JsonPropertyName("successfulItems")]
    public required IReadOnlyList<BatchCreateRelatedItemSuccessEntry> SuccessfulItems
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of related items that were not created. Each entry includes an error code and message. Possible error codes include: CASE_NOT_FOUND - No case exists with the specified case ID. VALIDATION_ERROR - The request contains invalid input. CONFLICT - Another operation is in progress on the case, such as a concurrent update or a merge of the case into another case. THROTTLED - The request rate exceeded the allowed limit. ACCESS_DENIED - The caller lacks permission to perform the operation. SERVICE_QUOTA_EXCEEDED - The request exceeded a service quota. DOMAIN_NOT_FOUND - The case domain was del
    /// </summary>
    [JsonPropertyName("failedItems")]
    public required IReadOnlyList<BatchCreateRelatedItemErrorEntry> FailedItems
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchCreateRelatedItemResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulItems.ValueEquals(other.SuccessfulItems)
            && FailedItems.ValueEquals(other.FailedItems)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulItems);
        hash.AddValue(FailedItems);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
