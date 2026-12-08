using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetAttachedFileResponse
{
    /// <summary>
    /// The unique identifier of the attached file resource (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileArn")]
    public string? FileArn { get; init; }

    /// <summary>
    /// The unique identifier of the attached file resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileId")]
    public string? FileId { get; init; }

    /// <summary>
    /// The time of Creation of the file resource as an ISO timestamp. It's specified in ISO 8601 format: yyyy-MM-ddThh:mm:ss.SSSZ. For example, 2024-05-03T02:41:28.172Z.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public string? CreationTime { get; init; }

    /// <summary>
    /// The current status of the attached file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileStatus")]
    public FileStatus? FileStatus { get; init; }

    /// <summary>
    /// A case-sensitive name of the attached file being uploaded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileName")]
    public string? FileName { get; init; }

    /// <summary>
    /// The size of the attached file in bytes.
    /// </summary>
    [JsonPropertyName("FileSizeInBytes")]
    public required int FileSizeInBytes { get; init; }

    /// <summary>
    /// The resource to which the attached file is (being) uploaded to. The supported resources are Cases, Email, and Task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedResourceArn")]
    public string? AssociatedResourceArn { get; init; }

    /// <summary>
    /// The use case for the file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileUseCaseType")]
    public FileUseCaseType? FileUseCaseType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBy")]
    public CreatedByInfo? CreatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DownloadUrlMetadata")]
    public DownloadUrlMetadata? DownloadUrlMetadata { get; init; }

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

    public virtual bool Equals(GetAttachedFileResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FileArn.ValueEquals(other.FileArn)
            && FileId.ValueEquals(other.FileId)
            && CreationTime.ValueEquals(other.CreationTime)
            && FileStatus.ValueEquals(other.FileStatus)
            && FileName.ValueEquals(other.FileName)
            && FileSizeInBytes.ValueEquals(other.FileSizeInBytes)
            && AssociatedResourceArn.ValueEquals(other.AssociatedResourceArn)
            && FileUseCaseType.ValueEquals(other.FileUseCaseType)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && DownloadUrlMetadata.ValueEquals(other.DownloadUrlMetadata)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FileArn);
        hash.AddValue(FileId);
        hash.AddValue(CreationTime);
        hash.AddValue(FileStatus);
        hash.AddValue(FileName);
        hash.AddValue(FileSizeInBytes);
        hash.AddValue(AssociatedResourceArn);
        hash.AddValue(FileUseCaseType);
        hash.AddValue(CreatedBy);
        hash.AddValue(DownloadUrlMetadata);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
