using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record FilterGroup
{
    /// <summary>
    /// The type of logical relationship between the dimensions of the Filter group.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeAmazonConnectServiceCalculatedAttributesApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Object that holds the attributes to filter on.
    /// </summary>
    [JsonPropertyName("Dimensions")]
    public required IReadOnlyList<FilterDimension> Dimensions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FilterGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Dimensions.ValueEquals(other.Dimensions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Dimensions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
