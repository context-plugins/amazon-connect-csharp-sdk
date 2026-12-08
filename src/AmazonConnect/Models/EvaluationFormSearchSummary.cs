using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormSearchSummary
{
    /// <summary>
    /// The unique identifier for the evaluation form.
    /// </summary>
    [JsonPropertyName("EvaluationFormId")]
    public required string EvaluationFormId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the evaluation form resource.
    /// </summary>
    [JsonPropertyName("EvaluationFormArn")]
    public required string EvaluationFormArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The title of the evaluation form.
    /// </summary>
    [JsonPropertyName("Title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the evaluation form.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusEvaluationFormSearchSummary Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the evaluation form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// When the evaluation form was created.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// Who created the evaluation form.
    /// </summary>
    [JsonPropertyName("CreatedBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the evaluation form was last changed.
    /// </summary>
    [JsonPropertyName("LastModifiedTime")]
    public required DateTimeOffset LastModifiedTime { get; init; }

    /// <summary>
    /// Who changed the evaluation form.
    /// </summary>
    [JsonPropertyName("LastModifiedBy")]
    public required string LastModifiedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the evaluation format was last activated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastActivatedTime")]
    public DateTimeOffset? LastActivatedTime { get; init; }

    /// <summary>
    /// The ID of user who last activated evaluation form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastActivatedBy")]
    public string? LastActivatedBy { get; init; }

    /// <summary>
    /// Latest version of the evaluation form.
    /// </summary>
    [JsonPropertyName("LatestVersion")]
    public required int LatestVersion { get; init; }

    /// <summary>
    /// Active version of the evaluation form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveVersion")]
    public int? ActiveVersion { get; init; }

    /// <summary>
    /// Whether automated evaluation is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoEvaluationEnabled")]
    public bool? AutoEvaluationEnabled { get; init; }

    /// <summary>
    /// The language of the evaluation form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationFormLanguage")]
    public EvaluationFormLanguage? EvaluationFormLanguage { get; init; }

    /// <summary>
    /// The contact interaction type for this evaluation form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactInteractionType")]
    public ContactInteractionType? ContactInteractionType { get; init; }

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

    /// <summary>
    /// The AI version to use for the evaluation form. This specifies which AI model version is used for automated evaluations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AIVersion")]
    public string? AiVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormSearchSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvaluationFormId.ValueEquals(other.EvaluationFormId)
            && EvaluationFormArn.ValueEquals(other.EvaluationFormArn)
            && Title.ValueEquals(other.Title)
            && Status.ValueEquals(other.Status)
            && Description.ValueEquals(other.Description)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && LastActivatedTime.ValueEquals(other.LastActivatedTime)
            && LastActivatedBy.ValueEquals(other.LastActivatedBy)
            && LatestVersion.ValueEquals(other.LatestVersion)
            && ActiveVersion.ValueEquals(other.ActiveVersion)
            && AutoEvaluationEnabled.ValueEquals(other.AutoEvaluationEnabled)
            && EvaluationFormLanguage.ValueEquals(other.EvaluationFormLanguage)
            && ContactInteractionType.ValueEquals(other.ContactInteractionType)
            && Tags.ValueEquals(other.Tags)
            && AiVersion.ValueEquals(other.AiVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvaluationFormId);
        hash.AddValue(EvaluationFormArn);
        hash.AddValue(Title);
        hash.AddValue(Status);
        hash.AddValue(Description);
        hash.AddValue(CreatedTime);
        hash.AddValue(CreatedBy);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(LastActivatedTime);
        hash.AddValue(LastActivatedBy);
        hash.AddValue(LatestVersion);
        hash.AddValue(ActiveVersion);
        hash.AddValue(AutoEvaluationEnabled);
        hash.AddValue(EvaluationFormLanguage);
        hash.AddValue(ContactInteractionType);
        hash.AddValue(Tags);
        hash.AddValue(AiVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
