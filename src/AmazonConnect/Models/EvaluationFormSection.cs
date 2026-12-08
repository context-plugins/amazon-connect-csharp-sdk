using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormSection
{
    /// <summary>
    /// The title of the section.
    /// </summary>
    [JsonPropertyName("Title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the section. An identifier must be unique within the evaluation form.
    /// </summary>
    [JsonPropertyName("RefId")]
    public required string RefId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The instructions of the section.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Instructions")]
    public string? Instructions { get; init; }

    /// <summary>
    /// The items of the section.
    /// </summary>
    [JsonPropertyName("Items")]
    public required IReadOnlyList<EvaluationFormItem> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scoring weight of the section.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Weight")]
    public double? Weight { get; init; }

    /// <summary>
    /// The flag to exclude the section from scoring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsExcludedFromScoring")]
    public bool? IsExcludedFromScoring { get; init; }

    /// <summary>
    /// The score thresholds for performance categories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreThresholds")]
    public IReadOnlyList<EvaluationFormScoreThreshold>? ScoreThresholds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormSection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && RefId.ValueEquals(other.RefId)
            && Instructions.ValueEquals(other.Instructions)
            && Items.ValueEquals(other.Items)
            && Weight.ValueEquals(other.Weight)
            && IsExcludedFromScoring.ValueEquals(other.IsExcludedFromScoring)
            && ScoreThresholds.ValueEquals(other.ScoreThresholds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(RefId);
        hash.AddValue(Instructions);
        hash.AddValue(Items);
        hash.AddValue(Weight);
        hash.AddValue(IsExcludedFromScoring);
        hash.AddValue(ScoreThresholds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
