using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record FieldsConfiguration
{
    /// <summary>
    /// The fields whose values to take from the source case. Each field must exist on the source case and must be a field that can be merged. Don't list the same field more than once.
    /// </summary>
    [JsonPropertyName("fieldIds")]
    public required IReadOnlyList<FieldIdentifier> FieldIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the case to take the field values from. This must be the secondary case.
    /// </summary>
    [JsonPropertyName("sourceCaseId")]
    public required string SourceCaseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldsConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FieldIds.ValueEquals(other.FieldIds)
            && SourceCaseId.ValueEquals(other.SourceCaseId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FieldIds);
        hash.AddValue(SourceCaseId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
