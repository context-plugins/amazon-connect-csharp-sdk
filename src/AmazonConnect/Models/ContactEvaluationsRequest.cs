using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactEvaluationsRequest
{
    /// <summary>
    /// A map of question identifiers to answer value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Answers")]
    public IReadOnlyDictionary<string, EvaluationAnswerInput>? Answers
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A map of question identifiers to note value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public IReadOnlyDictionary<string, EvaluationNote>? Notes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedBy")]
    public EvaluatorUserUnion? UpdatedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactEvaluationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Answers.ValueEquals(other.Answers)
            && Notes.ValueEquals(other.Notes)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Answers);
        hash.AddValue(Notes);
        hash.AddValue(UpdatedBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
