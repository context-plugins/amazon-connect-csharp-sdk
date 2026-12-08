using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetEvaluationFormValidationResponse
{
    /// <summary>
    /// The current status of the validation process. Valid values: IN_PROGRESS, COMPLETED, FAILED.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusGetEvaluationFormValidationResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason the validation failed. This field is populated only when the status is FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureReason")]
    public string? FailureReason { get; init; }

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
    /// The timestamp when the validation process was started.
    /// </summary>
    [JsonPropertyName("StartedTime")]
    public required DateTimeOffset StartedTime { get; init; }

    /// <summary>
    /// A list of findings from the validation process. Each finding identifies a structural issue or quality improvement for the evaluation form, and may include a suggested fix. This field is populated when the status is COMPLETED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Findings")]
    public IReadOnlyList<EvaluationFormValidationFinding>? Findings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEvaluationFormValidationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && FailureReason.ValueEquals(other.FailureReason)
            && EvaluationFormId.ValueEquals(other.EvaluationFormId)
            && EvaluationFormVersion.ValueEquals(other.EvaluationFormVersion)
            && StartedTime.ValueEquals(other.StartedTime)
            && Findings.ValueEquals(other.Findings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(FailureReason);
        hash.AddValue(EvaluationFormId);
        hash.AddValue(EvaluationFormVersion);
        hash.AddValue(StartedTime);
        hash.AddValue(Findings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
