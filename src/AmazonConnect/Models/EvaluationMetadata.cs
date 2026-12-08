using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationMetadata
{
    /// <summary>
    /// The identifier of the contact in this instance of Connect Customer.
    /// </summary>
    [JsonPropertyName("ContactId")]
    public required string ContactId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who last updated the evaluation.
    /// </summary>
    [JsonPropertyName("EvaluatorArn")]
    public required string EvaluatorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the agent who performed the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactAgentId")]
    public string? ContactAgentId { get; init; }

    /// <summary>
    /// The calibration session ID that this evaluation belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CalibrationSessionId")]
    public string? CalibrationSessionId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public EvaluationScore? Score { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoEvaluation")]
    public AutoEvaluationDetails? AutoEvaluation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Acknowledgement")]
    public EvaluationAcknowledgement? Acknowledgement { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Review")]
    public EvaluationReviewMetadata? Review { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactParticipant")]
    public EvaluationContactParticipant? ContactParticipant { get; init; }

    /// <summary>
    /// Identifier of the sampling job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SamplingJobId")]
    public string? SamplingJobId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
