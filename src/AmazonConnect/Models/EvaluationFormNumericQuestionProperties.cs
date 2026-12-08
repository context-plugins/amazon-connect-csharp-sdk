using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormNumericQuestionProperties
{
    /// <summary>
    /// The minimum answer value.
    /// </summary>
    [JsonPropertyName("MinValue")]
    public required int MinValue { get; init; }

    /// <summary>
    /// The maximum answer value.
    /// </summary>
    [JsonPropertyName("MaxValue")]
    public required int MaxValue { get; init; }

    /// <summary>
    /// The scoring options of the numeric question.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public IReadOnlyList<EvaluationFormNumericQuestionOption>? Options { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Automation")]
    public EvaluationFormNumericQuestionAutomation? Automation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormNumericQuestionProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MinValue.ValueEquals(other.MinValue)
            && MaxValue.ValueEquals(other.MaxValue)
            && Options.ValueEquals(other.Options)
            && Automation.ValueEquals(other.Automation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MinValue);
        hash.AddValue(MaxValue);
        hash.AddValue(Options);
        hash.AddValue(Automation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
