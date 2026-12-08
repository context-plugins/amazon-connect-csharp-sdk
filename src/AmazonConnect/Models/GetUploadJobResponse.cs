using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetUploadJobResponse
{
    /// <summary>
    /// The unique identifier of the upload job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobId")]
    public string? JobId { get; init; }

    /// <summary>
    /// The unique name of the upload job. Could be a file name to identify the upload job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// The status describing the status for the upload job. The following are Valid Values: CREATED: The upload job has been created, but has not started processing yet. IN_PROGRESS: The upload job is currently in progress, ingesting and processing the profile data. PARTIALLY_SUCCEEDED: The upload job has successfully completed the ingestion and processing of all profile data. SUCCEEDED: The upload job has successfully completed the ingestion and processing of all profile data. FAILED: The upload job has failed to complete. STOPPED: The upload job has been manually stopped or terminated before comple
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonConnectServiceUploadJobsApi? Status { get; init; }

    /// <summary>
    /// The reason for the current status of the upload job. Possible reasons: VALIDATION_FAILURE: The upload job has encountered an error or issue and was unable to complete the profile data ingestion. INTERNAL_FAILURE: Failure caused from service side
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public StatusReason? StatusReason { get; init; }

    /// <summary>
    /// The timestamp when the upload job was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the upload job was completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompletedAt")]
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>
    /// The mapping between CSV Columns and Profile Object attributes for the upload job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fields")]
    public IReadOnlyDictionary<string, ObjectTypeField>? Fields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The unique key columns used for de-duping the keys in the upload job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueKey")]
    public string? UniqueKey { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultsSummary")]
    public ResultsSummary? ResultsSummary { get; init; }

    /// <summary>
    /// The expiry duration for the profiles ingested with the upload job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataExpiry")]
    public int? DataExpiry { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetUploadJobResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobId.ValueEquals(other.JobId)
            && DisplayName.ValueEquals(other.DisplayName)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CompletedAt.ValueEquals(other.CompletedAt)
            && Fields.ValueEquals(other.Fields)
            && UniqueKey.ValueEquals(other.UniqueKey)
            && ResultsSummary.ValueEquals(other.ResultsSummary)
            && DataExpiry.ValueEquals(other.DataExpiry)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobId);
        hash.AddValue(DisplayName);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(CreatedAt);
        hash.AddValue(CompletedAt);
        hash.AddValue(Fields);
        hash.AddValue(UniqueKey);
        hash.AddValue(ResultsSummary);
        hash.AddValue(DataExpiry);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
