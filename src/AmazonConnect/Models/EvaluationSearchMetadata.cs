using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationSearchMetadata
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
    /// The Amazon Resource Name (ARN) of the person who evaluated the contact.
    /// </summary>
    [JsonPropertyName("EvaluatorArn")]
    public required string EvaluatorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID of the agent who handled the contact.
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

    /// <summary>
    /// The total evaluation score expressed as a percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScorePercentage")]
    public double? ScorePercentage { get; init; }

    /// <summary>
    /// The flag that marks the item as automatic fail. If the item or a child item gets an automatic fail answer, this flag is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreAutomaticFail")]
    public bool? ScoreAutomaticFail { get; init; }

    /// <summary>
    /// The flag to mark the item as not applicable for scoring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreNotApplicable")]
    public bool? ScoreNotApplicable { get; init; }

    /// <summary>
    /// Whether auto-evaluation is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoEvaluationEnabled")]
    public bool? AutoEvaluationEnabled { get; init; }

    /// <summary>
    /// The status of the contact auto evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoEvaluationStatus")]
    public AutoEvaluationStatusEvaluationSummary? AutoEvaluationStatus { get; init; }

    /// <summary>
    /// When the evaluation was acknowledged by the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcknowledgedTime")]
    public DateTimeOffset? AcknowledgedTime { get; init; }

    /// <summary>
    /// The agent who acknowledged the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcknowledgedBy")]
    public string? AcknowledgedBy { get; init; }

    /// <summary>
    /// The comment from the agent when they acknowledged the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcknowledgerComment")]
    public string? AcknowledgerComment { get; init; }

    /// <summary>
    /// Identifier of the sampling job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SamplingJobId")]
    public string? SamplingJobId { get; init; }

    /// <summary>
    /// Identifier for the review.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReviewId")]
    public string? ReviewId { get; init; }

    /// <summary>
    /// Role of a contact participant in the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactParticipantRole")]
    public ContactParticipantRoleAmazonConnectServiceOperationsApi? ContactParticipantRole { get; init; }

    /// <summary>
    /// Identifier for a contact participant in the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactParticipantId")]
    public string? ContactParticipantId { get; init; }

    /// <summary>
    /// The points earned for the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EarnedPoints")]
    public int? EarnedPoints { get; init; }

    /// <summary>
    /// The maximum base points possible for the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxBasePoint")]
    public int? MaxBasePoint { get; init; }

    /// <summary>
    /// The performance category for the evaluation score.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceCategory")]
    public PerformanceCategoryAmazonConnectServiceOperationsApi? PerformanceCategory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
