using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationForm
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
    /// A version of the evaluation form.
    /// </summary>
    [JsonPropertyName("EvaluationFormVersion")]
    public required int EvaluationFormVersion { get; init; }

    /// <summary>
    /// The flag indicating whether the evaluation form is locked for changes.
    /// </summary>
    [JsonPropertyName("Locked")]
    public required bool Locked { get; init; }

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
    /// A title of the evaluation form.
    /// </summary>
    [JsonPropertyName("Title")]
    public required string Title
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
    /// The status of the evaluation form.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAmazonConnectServiceEvaluationFormsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Items that are part of the evaluation form. The total number of sections and questions must not exceed 100 each. Questions must be contained in a section.
    /// </summary>
    [JsonPropertyName("Items")]
    public required IReadOnlyList<EvaluationFormItem> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoringStrategy")]
    public EvaluationFormScoringStrategy? ScoringStrategy { get; init; }

    /// <summary>
    /// The timestamp for when the evaluation form was created.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who created the evaluation form.
    /// </summary>
    [JsonPropertyName("CreatedBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the evaluation form was last updated.
    /// </summary>
    [JsonPropertyName("LastModifiedTime")]
    public required DateTimeOffset LastModifiedTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who last updated the evaluation form.
    /// </summary>
    [JsonPropertyName("LastModifiedBy")]
    public required string LastModifiedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoEvaluationConfiguration")]
    public EvaluationFormAutoEvaluationConfiguration? AutoEvaluationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReviewConfiguration")]
    public EvaluationReviewConfiguration? ReviewConfiguration { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetConfiguration")]
    public EvaluationFormTargetConfiguration? TargetConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LanguageConfiguration")]
    public EvaluationFormLanguageConfiguration? LanguageConfiguration { get; init; }

    /// <summary>
    /// The status of the most recent validation run for this evaluation form. Valid values: IN_PROGRESS, COMPLETED, FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestValidationStatus")]
    public LatestValidationStatus? LatestValidationStatus { get; init; }

    /// <summary>
    /// The timestamp when the most recent validation was started for this evaluation form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastValidationTime")]
    public DateTimeOffset? LastValidationTime { get; init; }

    /// <summary>
    /// The AI version to use for the evaluation form. This specifies which AI model version is used for automated evaluations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AIVersion")]
    public string? AiVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationForm? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvaluationFormId.ValueEquals(other.EvaluationFormId)
            && EvaluationFormVersion.ValueEquals(other.EvaluationFormVersion)
            && Locked.ValueEquals(other.Locked)
            && EvaluationFormArn.ValueEquals(other.EvaluationFormArn)
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && Items.ValueEquals(other.Items)
            && ScoringStrategy.ValueEquals(other.ScoringStrategy)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && AutoEvaluationConfiguration.ValueEquals(other.AutoEvaluationConfiguration)
            && ReviewConfiguration.ValueEquals(other.ReviewConfiguration)
            && Tags.ValueEquals(other.Tags)
            && TargetConfiguration.ValueEquals(other.TargetConfiguration)
            && LanguageConfiguration.ValueEquals(other.LanguageConfiguration)
            && LatestValidationStatus.ValueEquals(other.LatestValidationStatus)
            && LastValidationTime.ValueEquals(other.LastValidationTime)
            && AiVersion.ValueEquals(other.AiVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvaluationFormId);
        hash.AddValue(EvaluationFormVersion);
        hash.AddValue(Locked);
        hash.AddValue(EvaluationFormArn);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(Items);
        hash.AddValue(ScoringStrategy);
        hash.AddValue(CreatedTime);
        hash.AddValue(CreatedBy);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(AutoEvaluationConfiguration);
        hash.AddValue(ReviewConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(TargetConfiguration);
        hash.AddValue(LanguageConfiguration);
        hash.AddValue(LatestValidationStatus);
        hash.AddValue(LastValidationTime);
        hash.AddValue(AiVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
