using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record BatchCreateDataTableValueSuccessResult
{
    /// <summary>
    /// The result's primary values.
    /// </summary>
    [JsonPropertyName("PrimaryValues")]
    public required IReadOnlyList<PrimaryValue> PrimaryValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The result's attribute name.
    /// </summary>
    [JsonPropertyName("AttributeName")]
    public required string AttributeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The result's record ID.
    /// </summary>
    [JsonPropertyName("RecordId")]
    public required string RecordId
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

    public virtual bool Equals(BatchCreateDataTableValueSuccessResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrimaryValues.ValueEquals(other.PrimaryValues)
            && AttributeName.ValueEquals(other.AttributeName)
            && RecordId.ValueEquals(other.RecordId)
            && LockVersion.ValueEquals(other.LockVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrimaryValues);
        hash.AddValue(AttributeName);
        hash.AddValue(RecordId);
        hash.AddValue(LockVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
