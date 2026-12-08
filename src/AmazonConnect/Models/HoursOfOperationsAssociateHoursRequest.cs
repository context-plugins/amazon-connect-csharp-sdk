using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record HoursOfOperationsAssociateHoursRequest
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of the parent hours of operation resources to associate with the child hours of operation resource.
    /// </summary>
    [JsonPropertyName("ParentHoursOfOperationConfigs")]
    public required IReadOnlyList<ParentHoursOfOperationConfig> ParentHoursOfOperationConfigs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HoursOfOperationsAssociateHoursRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParentHoursOfOperationConfigs.ValueEquals(other.ParentHoursOfOperationConfigs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParentHoursOfOperationConfigs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
