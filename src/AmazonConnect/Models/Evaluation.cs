using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record Evaluation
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

    [JsonPropertyName("Metadata")]
    public required EvaluationMetadata Metadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map of question identifiers to answer value.
    /// </summary>
    [JsonPropertyName("Answers")]
    public required IReadOnlyDictionary<string, EvaluationAnswerOutput> Answers
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// A map of question identifiers to note value.
    /// </summary>
    [JsonPropertyName("Notes")]
    public required IReadOnlyDictionary<string, EvaluationNote> Notes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The status of the contact evaluation.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusDraft Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map of item (section or question) identifiers to score value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scores")]
    public IReadOnlyDictionary<string, EvaluationScore>? Scores
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The timestamp for when the evaluation was created.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// The timestamp for when the evaluation was last updated.
    /// </summary>
    [JsonPropertyName("LastModifiedTime")]
    public required DateTimeOffset LastModifiedTime { get; init; }

    /// <summary>
    /// Type of the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationType")]
    public EvaluationType? EvaluationType { get; init; }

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

    public virtual bool Equals(Evaluation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvaluationId.ValueEquals(other.EvaluationId)
            && EvaluationArn.ValueEquals(other.EvaluationArn)
            && Metadata.ValueEquals(other.Metadata)
            && Answers.ValueEquals(other.Answers)
            && Notes.ValueEquals(other.Notes)
            && Status.ValueEquals(other.Status)
            && Scores.ValueEquals(other.Scores)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && EvaluationType.ValueEquals(other.EvaluationType)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvaluationId);
        hash.AddValue(EvaluationArn);
        hash.AddValue(Metadata);
        hash.AddValue(Answers);
        hash.AddValue(Notes);
        hash.AddValue(Status);
        hash.AddValue(Scores);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(EvaluationType);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
