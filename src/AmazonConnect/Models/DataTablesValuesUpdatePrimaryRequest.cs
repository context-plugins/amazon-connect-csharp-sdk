using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DataTablesValuesUpdatePrimaryRequest
{
    /// <summary>
    /// The current primary values for the record. Required and must include values for all primary attributes. Fails if the table has primary attributes and some primary values are omitted.
    /// </summary>
    [JsonPropertyName("PrimaryValues")]
    public required IReadOnlyList<PrimaryValue> PrimaryValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new primary values for the record. Required and must include values for all primary attributes. The combination must be unique within the table.
    /// </summary>
    [JsonPropertyName("NewPrimaryValues")]
    public required IReadOnlyList<PrimaryValue> NewPrimaryValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("LockVersion")]
    public required DataTableLockVersion LockVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataTablesValuesUpdatePrimaryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrimaryValues.ValueEquals(other.PrimaryValues)
            && NewPrimaryValues.ValueEquals(other.NewPrimaryValues)
            && LockVersion.ValueEquals(other.LockVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrimaryValues);
        hash.AddValue(NewPrimaryValues);
        hash.AddValue(LockVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
