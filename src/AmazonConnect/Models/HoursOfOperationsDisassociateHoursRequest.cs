using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record HoursOfOperationsDisassociateHoursRequest
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of the parent hours of operation resources to disassociate with the child hours of operation resource.
    /// </summary>
    [JsonPropertyName("ParentHoursOfOperationIds")]
    public required IReadOnlyList<string> ParentHoursOfOperationIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HoursOfOperationsDisassociateHoursRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParentHoursOfOperationIds.ValueEquals(other.ParentHoursOfOperationIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParentHoursOfOperationIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
