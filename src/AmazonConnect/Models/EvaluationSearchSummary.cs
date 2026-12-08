using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationSearchSummary
{
    /// <summary>
    /// A unique identifier for the contact evaluation.
    /// </summary>
    [JsonPropertyName("EvaluationId")]
    public required string EvaluationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the contact evaluation resource.
    /// </summary>
    [JsonPropertyName("EvaluationArn")]
    public required string EvaluationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the evaluation form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationFormId")]
    public string? EvaluationFormId { get; init; }

    /// <summary>
    /// A version of the evaluation form.
    /// </summary>
    [JsonPropertyName("EvaluationFormVersion")]
    public required int EvaluationFormVersion { get; init; }

    /// <summary>
    /// Title of the evaluation form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationFormTitle")]
    public string? EvaluationFormTitle { get; init; }

    [JsonPropertyName("Metadata")]
    public required EvaluationSearchMetadata Metadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the evaluation.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusEvaluationSearchSummary Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationType")]
    public EvaluationType? EvaluationType { get; init; }

    /// <summary>
    /// The date and time when the evaluation was created, in UTC time.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// The date and time when the evaluation was modified last time, in UTC time.
    /// </summary>
    [JsonPropertyName("LastModifiedTime")]
    public required DateTimeOffset LastModifiedTime { get; init; }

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

    public virtual bool Equals(EvaluationSearchSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvaluationId.ValueEquals(other.EvaluationId)
            && EvaluationArn.ValueEquals(other.EvaluationArn)
            && EvaluationFormId.ValueEquals(other.EvaluationFormId)
            && EvaluationFormVersion.ValueEquals(other.EvaluationFormVersion)
            && EvaluationFormTitle.ValueEquals(other.EvaluationFormTitle)
            && Metadata.ValueEquals(other.Metadata)
            && Status.ValueEquals(other.Status)
            && EvaluationType.ValueEquals(other.EvaluationType)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvaluationId);
        hash.AddValue(EvaluationArn);
        hash.AddValue(EvaluationFormId);
        hash.AddValue(EvaluationFormVersion);
        hash.AddValue(EvaluationFormTitle);
        hash.AddValue(Metadata);
        hash.AddValue(Status);
        hash.AddValue(EvaluationType);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
