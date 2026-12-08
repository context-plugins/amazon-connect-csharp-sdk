using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AttachedFilesRequestStartAttachedFileUpload
{
    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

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
    /// Optional override for the expiry of the pre-signed S3 URL in seconds. The default value is 300.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UrlExpiryInSeconds")]
    public int? UrlExpiryInSeconds { get; init; }

    /// <summary>
    /// The use case for the file. Only ATTACHMENTS are supported.
    /// </summary>
    [JsonPropertyName("FileUseCaseType")]
    public required FileUseCaseTypeAttachedFilesRequest FileUseCaseType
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

    public virtual bool Equals(AttachedFilesRequestStartAttachedFileUpload? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && FileName.ValueEquals(other.FileName)
            && FileSizeInBytes.ValueEquals(other.FileSizeInBytes)
            && UrlExpiryInSeconds.ValueEquals(other.UrlExpiryInSeconds)
            && FileUseCaseType.ValueEquals(other.FileUseCaseType)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(FileName);
        hash.AddValue(FileSizeInBytes);
        hash.AddValue(UrlExpiryInSeconds);
        hash.AddValue(FileUseCaseType);
        hash.AddValue(CreatedBy);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
