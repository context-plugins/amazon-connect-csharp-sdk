using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record QueuesDisassociateQuickConnectsRequest
{
    /// <summary>
    /// The quick connects to disassociate from the queue.
    /// </summary>
    [JsonPropertyName("QuickConnectIds")]
    public required IReadOnlyList<string> QuickConnectIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueuesDisassociateQuickConnectsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QuickConnectIds.ValueEquals(other.QuickConnectIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QuickConnectIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
