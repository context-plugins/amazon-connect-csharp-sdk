using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DisassociateWorkspaceResponse
{
    /// <summary>
    /// A list of resources that were successfully disassociated from the workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessfulList")]
    public IReadOnlyList<SuccessfulBatchAssociationSummary>? SuccessfulList { get; init; }

    /// <summary>
    /// A list of resources that failed to be disassociated from the workspace, including error details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedList")]
    public IReadOnlyList<FailedBatchAssociationSummary>? FailedList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DisassociateWorkspaceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulList.ValueEquals(other.SuccessfulList)
            && FailedList.ValueEquals(other.FailedList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulList);
        hash.AddValue(FailedList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
