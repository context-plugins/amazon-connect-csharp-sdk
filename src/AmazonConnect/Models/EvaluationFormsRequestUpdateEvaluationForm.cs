using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormsRequestUpdateEvaluationForm
{
    /// <summary>
    /// A version of the evaluation form to update.
    /// </summary>
    [JsonPropertyName("EvaluationFormVersion")]
    public required int EvaluationFormVersion { get; init; }

    /// <summary>
    /// A flag indicating whether the operation must create a new version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateNewVersion")]
    public bool? CreateNewVersion { get; init; }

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
    [JsonPropertyName("ReviewConfiguration")]
    public EvaluationReviewConfiguration? ReviewConfiguration { get; init; }

    /// <summary>
    /// A boolean flag indicating whether to update evaluation form to draft state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AsDraft")]
    public bool? AsDraft { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetConfiguration")]
    public EvaluationFormTargetConfiguration? TargetConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LanguageConfiguration")]
    public EvaluationFormLanguageConfiguration? LanguageConfiguration { get; init; }

    /// <summary>
    /// The AI version to use for the evaluation form. This specifies which AI model version is used for automated evaluations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AIVersion")]
    public string? AiVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormsRequestUpdateEvaluationForm? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvaluationFormVersion.ValueEquals(other.EvaluationFormVersion)
            && CreateNewVersion.ValueEquals(other.CreateNewVersion)
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && Items.ValueEquals(other.Items)
            && ScoringStrategy.ValueEquals(other.ScoringStrategy)
            && AutoEvaluationConfiguration.ValueEquals(other.AutoEvaluationConfiguration)
            && ReviewConfiguration.ValueEquals(other.ReviewConfiguration)
            && AsDraft.ValueEquals(other.AsDraft)
            && ClientToken.ValueEquals(other.ClientToken)
            && TargetConfiguration.ValueEquals(other.TargetConfiguration)
            && LanguageConfiguration.ValueEquals(other.LanguageConfiguration)
            && AiVersion.ValueEquals(other.AiVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvaluationFormVersion);
        hash.AddValue(CreateNewVersion);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(Items);
        hash.AddValue(ScoringStrategy);
        hash.AddValue(AutoEvaluationConfiguration);
        hash.AddValue(ReviewConfiguration);
        hash.AddValue(AsDraft);
        hash.AddValue(ClientToken);
        hash.AddValue(TargetConfiguration);
        hash.AddValue(LanguageConfiguration);
        hash.AddValue(AiVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
