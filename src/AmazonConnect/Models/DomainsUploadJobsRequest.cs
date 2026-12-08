using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsUploadJobsRequest
{
    /// <summary>
    /// The unique name of the upload job. Could be a file name to identify the upload job.
    /// </summary>
    [JsonPropertyName("DisplayName")]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The mapping between CSV Columns and Profile Object attributes. A map of the name and ObjectType field.
    /// </summary>
    [JsonPropertyName("Fields")]
    public required IReadOnlyDictionary<string, ObjectTypeField> Fields
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The unique key columns for de-duping the profiles used to map data to the profile.
    /// </summary>
    [JsonPropertyName("UniqueKey")]
    public required string UniqueKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expiry duration for the profiles ingested with the job. If not provided, the system default of 2 weeks is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataExpiry")]
    public int? DataExpiry { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainsUploadJobsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DisplayName.ValueEquals(other.DisplayName)
            && Fields.ValueEquals(other.Fields)
            && UniqueKey.ValueEquals(other.UniqueKey)
            && DataExpiry.ValueEquals(other.DataExpiry)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DisplayName);
        hash.AddValue(Fields);
        hash.AddValue(UniqueKey);
        hash.AddValue(DataExpiry);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
