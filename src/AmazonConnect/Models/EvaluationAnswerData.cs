using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record EvaluationAnswerData
{
    /// <summary>
    /// The string value for an answer in a contact evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StringValue")]
    public string? StringValue { get; init; }

    /// <summary>
    /// The numeric value for an answer in a contact evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumericValue")]
    public double? NumericValue { get; init; }

    /// <summary>
    /// String values provided as answers to evaluation questions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StringValues")]
    public IReadOnlyList<string>? StringValues { get; init; }

    /// <summary>
    /// Date and time value provided as an answer to an evaluation question.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTimeValue")]
    public string? DateTimeValue { get; init; }

    /// <summary>
    /// The flag to mark the question as not applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotApplicable")]
    public bool? NotApplicable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationAnswerData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StringValue.ValueEquals(other.StringValue)
            && NumericValue.ValueEquals(other.NumericValue)
            && StringValues.ValueEquals(other.StringValues)
            && DateTimeValue.ValueEquals(other.DateTimeValue)
            && NotApplicable.ValueEquals(other.NotApplicable)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StringValue);
        hash.AddValue(NumericValue);
        hash.AddValue(StringValues);
        hash.AddValue(DateTimeValue);
        hash.AddValue(NotApplicable);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
