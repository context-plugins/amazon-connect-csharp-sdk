using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormSingleSelectQuestionProperties
{
    /// <summary>
    /// The answer options of the single select question.
    /// </summary>
    [JsonPropertyName("Options")]
    public required IReadOnlyList<EvaluationFormSingleSelectQuestionOption> Options
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display mode of the single select question.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayAs")]
    public DisplayAs? DisplayAs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Automation")]
    public EvaluationFormSingleSelectQuestionAutomation? Automation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormSingleSelectQuestionProperties? other)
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
