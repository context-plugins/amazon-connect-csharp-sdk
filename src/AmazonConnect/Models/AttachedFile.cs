using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AttachedFile
{
    /// <summary>
    /// The time of Creation of the file resource as an ISO timestamp. It's specified in ISO 8601 format: yyyy-MM-ddThh:mm:ss.SSSZ. For example, 2024-05-03T02:41:28.172Z.
    /// </summary>
    [JsonPropertyName("CreationTime")]
    public required string CreationTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the attached file resource (ARN).
    /// </summary>
    [JsonPropertyName("FileArn")]
    public required string FileArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the attached file resource.
    /// </summary>
    [JsonPropertyName("FileId")]
    public required string FileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A case-sensitive name of the attached file being uploaded.
    /// </summary>
    [JsonPropertyName("FileName")]
    public required string FileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The size of the attached file in bytes.
    /// </summary>
    [JsonPropertyName("FileSizeInBytes")]
    public required int FileSizeInBytes { get; init; }

    /// <summary>
    /// The current status of the attached file.
    /// </summary>
    [JsonPropertyName("FileStatus")]
    public required FileStatus FileStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBy")]
    public CreatedByInfo? CreatedBy { get; init; }

    /// <summary>
    /// The use case for the file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileUseCaseType")]
    public FileUseCaseType? FileUseCaseType { get; init; }

    /// <summary>
    /// The resource to which the attached file is (being) uploaded to. The supported resources are Cases, Email, and Task. This value must be a valid ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedResourceArn")]
    public string? AssociatedResourceArn { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource. For example, { "Tags": {"key1":"value1", "key2":"value2"} }.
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

    public virtual bool Equals(AttachedFile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreationTime.ValueEquals(other.CreationTime)
            && FileArn.ValueEquals(other.FileArn)
            && FileId.ValueEquals(other.FileId)
            && FileName.ValueEquals(other.FileName)
            && FileSizeInBytes.ValueEquals(other.FileSizeInBytes)
            && FileStatus.ValueEquals(other.FileStatus)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && FileUseCaseType.ValueEquals(other.FileUseCaseType)
            && AssociatedResourceArn.ValueEquals(other.AssociatedResourceArn)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreationTime);
        hash.AddValue(FileArn);
        hash.AddValue(FileId);
        hash.AddValue(FileName);
        hash.AddValue(FileSizeInBytes);
        hash.AddValue(FileStatus);
        hash.AddValue(CreatedBy);
        hash.AddValue(FileUseCaseType);
        hash.AddValue(AssociatedResourceArn);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
