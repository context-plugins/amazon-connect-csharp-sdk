using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AnalyticsDataInstanceAssociationsRequestBatchDisassociateAnalyticsDataSet
{
    /// <summary>
    /// An array of associated dataset identifiers to remove.
    /// </summary>
    [JsonPropertyName("DataSetIds")]
    public required IReadOnlyList<string> DataSetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the target account. Use to disassociate a dataset from a different account than the one containing the Connect Customer instance. If not specified, by default this value is the Amazon Web Services account that has the Connect Customer instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetAccountId")]
    public string? TargetAccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnalyticsDataInstanceAssociationsRequestBatchDisassociateAnalyticsDataSet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataSetIds.ValueEquals(other.DataSetIds)
            && TargetAccountId.ValueEquals(other.TargetAccountId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataSetIds);
        hash.AddValue(TargetAccountId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
