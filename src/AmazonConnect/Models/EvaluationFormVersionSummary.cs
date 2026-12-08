using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormVersionSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the evaluation form resource.
    /// </summary>
    [JsonPropertyName("EvaluationFormArn")]
    public required string EvaluationFormArn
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
    /// A version of the evaluation form.
    /// </summary>
    [JsonPropertyName("EvaluationFormVersion")]
    public required int EvaluationFormVersion { get; init; }

    /// <summary>
    /// The flag indicating whether the evaluation form is locked for changes.
    /// </summary>
    [JsonPropertyName("Locked")]
    public required bool Locked { get; init; }

    /// <summary>
    /// The status of the evaluation form.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusEvaluationFormVersionSummary Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the evaluation form was created.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who created the evaluation form.
    /// </summary>
    [JsonPropertyName("CreatedBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the evaluation form was last updated.
    /// </summary>
    [JsonPropertyName("LastModifiedTime")]
    public required DateTimeOffset LastModifiedTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who last updated the evaluation form.
    /// </summary>
    [JsonPropertyName("LastModifiedBy")]
    public required string LastModifiedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
