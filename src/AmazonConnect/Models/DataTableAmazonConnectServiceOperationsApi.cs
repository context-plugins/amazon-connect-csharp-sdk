using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record DataTableAmazonConnectServiceOperationsApi
{
    /// <summary>
    /// The human-readable name of the data table. Must be unique within the instance and conform to Connect naming standards.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the data table. Does not include version aliases.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the data table. Does not include version aliases.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IANA timezone identifier used when resolving time based dynamic values. Required even if no time slices are specified.
    /// </summary>
    [JsonPropertyName("TimeZone")]
    public required string TimeZone
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional description of the data table's purpose and contents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The data level that concurrent value edits are locked on. One of DATA_TABLE, PRIMARY_VALUE, ATTRIBUTE, VALUE, and NONE. Determines how concurrent edits are handled when multiple users attempt to modify values simultaneously.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValueLockLevel")]
    public ValueLockLevel? ValueLockLevel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LockVersion")]
    public DataTableLockVersion? LockVersion { get; init; }

    /// <summary>
    /// A unique identifier and alias for customer managed versions (not $LATEST or $SAVED).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Version")]
    public string? Version { get; init; }

    /// <summary>
    /// A description of the customer managed version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VersionDescription")]
    public string? VersionDescription { get; init; }

    /// <summary>
    /// The current status of the data table. One of PUBLISHED or SAVED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusDataTable? Status { get; init; }

    /// <summary>
    /// The timestamp when the data table was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTime")]
    public DateTimeOffset? CreatedTime { get; init; }

    /// <summary>
    /// The timestamp when the data table or any of its properties were last modified.
    /// </summary>
    [JsonPropertyName("LastModifiedTime")]
    public required DateTimeOffset LastModifiedTime { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the data table was last modified, used for region replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedRegion")]
    public string? LastModifiedRegion { get; init; }

    /// <summary>
    /// Key-value pairs for attribute based access control (TBAC or ABAC) and organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataTableAmazonConnectServiceOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && TimeZone.ValueEquals(other.TimeZone)
            && Description.ValueEquals(other.Description)
            && ValueLockLevel.ValueEquals(other.ValueLockLevel)
            && LockVersion.ValueEquals(other.LockVersion)
            && Version.ValueEquals(other.Version)
            && VersionDescription.ValueEquals(other.VersionDescription)
            && Status.ValueEquals(other.Status)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(TimeZone);
        hash.AddValue(Description);
        hash.AddValue(ValueLockLevel);
        hash.AddValue(LockVersion);
        hash.AddValue(Version);
        hash.AddValue(VersionDescription);
        hash.AddValue(Status);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedRegion);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
