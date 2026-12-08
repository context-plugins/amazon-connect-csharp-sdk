using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationSummary
{
    /// <summary>
    /// A unique identifier for the contact evaluation.
    /// </summary>
    [JsonPropertyName("EvaluationId")]
    public required string EvaluationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the contact evaluation resource.
    /// </summary>
    [JsonPropertyName("EvaluationArn")]
    public required string EvaluationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A title of the evaluation form.
    /// </summary>
    [JsonPropertyName("EvaluationFormTitle")]
    public required string EvaluationFormTitle
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The calibration session ID that this evaluation belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CalibrationSessionId")]
    public string? CalibrationSessionId { get; init; }

    /// <summary>
    /// The status of the contact evaluation.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusDraft Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether automated evaluation is enabled.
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
    /// The Amazon Resource Name (ARN) of the user who last updated the evaluation.
    /// </summary>
    [JsonPropertyName("EvaluatorArn")]
    public required string EvaluatorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public EvaluationScore? Score { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Acknowledgement")]
    public EvaluationAcknowledgementSummary? Acknowledgement { get; init; }

    /// <summary>
    /// Type of the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationType")]
    public EvaluationType? EvaluationType { get; init; }

    /// <summary>
    /// The timestamp for when the evaluation was created.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// The timestamp for when the evaluation was last updated.
    /// </summary>
    [JsonPropertyName("LastModifiedTime")]
    public required DateTimeOffset LastModifiedTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactParticipant")]
    public EvaluationContactParticipant? ContactParticipant { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
