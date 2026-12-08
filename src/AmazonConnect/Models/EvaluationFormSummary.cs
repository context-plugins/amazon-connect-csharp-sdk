using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormSummary
{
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
    /// The Amazon Resource Name (ARN) for the evaluation form resource.
    /// </summary>
    [JsonPropertyName("EvaluationFormArn")]
    public required string EvaluationFormArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A title of the evaluation form.
    /// </summary>
    [JsonPropertyName("Title")]
    public required string Title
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

    /// <summary>
    /// The timestamp for when the evaluation form was last activated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastActivatedTime")]
    public DateTimeOffset? LastActivatedTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who last activated the evaluation form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastActivatedBy")]
    public string? LastActivatedBy { get; init; }

    /// <summary>
    /// The version number of the latest evaluation form version.
    /// </summary>
    [JsonPropertyName("LatestVersion")]
    public required int LatestVersion { get; init; }

    /// <summary>
    /// The version of the active evaluation form version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveVersion")]
    public int? ActiveVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
