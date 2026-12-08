using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ListCondition
{
    /// <summary>
    /// The type of target list that will be used to filter the users.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetListType")]
    public TargetListType? TargetListType { get; init; }

    /// <summary>
    /// A list of Condition objects which would be applied together with an AND condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Conditions")]
    public IReadOnlyList<ConditionAmazonConnectServiceOperationsApi>? Conditions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListCondition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetListType.ValueEquals(other.TargetListType)
            && Conditions.ValueEquals(other.Conditions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetListType);
        hash.AddValue(Conditions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
