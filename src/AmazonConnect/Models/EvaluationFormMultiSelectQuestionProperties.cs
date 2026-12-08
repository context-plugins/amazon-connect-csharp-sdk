using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormMultiSelectQuestionProperties
{
    /// <summary>
    /// Options available for this multi-select question.
    /// </summary>
    [JsonPropertyName("Options")]
    public required IReadOnlyList<EvaluationFormMultiSelectQuestionOption> Options
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Display format for the multi-select question.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayAs")]
    public DisplayAsEvaluationFormMultiSelectQuestionProperties? DisplayAs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Automation")]
    public EvaluationFormMultiSelectQuestionAutomation? Automation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormMultiSelectQuestionProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Options.ValueEquals(other.Options)
            && DisplayAs.ValueEquals(other.DisplayAs)
            && Automation.ValueEquals(other.Automation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Options);
        hash.AddValue(DisplayAs);
        hash.AddValue(Automation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
