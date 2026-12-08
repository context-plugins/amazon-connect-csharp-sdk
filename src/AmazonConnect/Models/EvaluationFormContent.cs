using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormContent
{
    /// <summary>
    /// A version of the evaluation form.
    /// </summary>
    [JsonPropertyName("EvaluationFormVersion")]
    public required int EvaluationFormVersion { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoEvaluationConfiguration")]
    public EvaluationFormAutoEvaluationConfiguration? AutoEvaluationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetConfiguration")]
    public EvaluationFormTargetConfiguration? TargetConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LanguageConfiguration")]
    public EvaluationFormLanguageConfiguration? LanguageConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReviewConfiguration")]
    public EvaluationReviewConfiguration? ReviewConfiguration { get; init; }

    /// <summary>
    /// The AI version to use for the evaluation form. This specifies which AI model version is used for automated evaluations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AIVersion")]
    public string? AiVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormContent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvaluationFormVersion.ValueEquals(other.EvaluationFormVersion)
            && EvaluationFormId.ValueEquals(other.EvaluationFormId)
            && EvaluationFormArn.ValueEquals(other.EvaluationFormArn)
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && Items.ValueEquals(other.Items)
            && ScoringStrategy.ValueEquals(other.ScoringStrategy)
            && AutoEvaluationConfiguration.ValueEquals(other.AutoEvaluationConfiguration)
            && TargetConfiguration.ValueEquals(other.TargetConfiguration)
            && LanguageConfiguration.ValueEquals(other.LanguageConfiguration)
            && ReviewConfiguration.ValueEquals(other.ReviewConfiguration)
            && AiVersion.ValueEquals(other.AiVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvaluationFormVersion);
        hash.AddValue(EvaluationFormId);
        hash.AddValue(EvaluationFormArn);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(Items);
        hash.AddValue(ScoringStrategy);
        hash.AddValue(AutoEvaluationConfiguration);
        hash.AddValue(TargetConfiguration);
        hash.AddValue(LanguageConfiguration);
        hash.AddValue(ReviewConfiguration);
        hash.AddValue(AiVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
