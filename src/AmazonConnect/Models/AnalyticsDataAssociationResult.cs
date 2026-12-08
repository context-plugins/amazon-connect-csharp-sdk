using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AnalyticsDataAssociationResult
{
    /// <summary>
    /// The identifier of the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSetId")]
    public string? DataSetId { get; init; }

    /// <summary>
    /// The identifier of the target account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetAccountId")]
    public string? TargetAccountId { get; init; }

    /// <summary>
    /// The Resource Access Manager share ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceShareId")]
    public string? ResourceShareId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Resource Access Manager share.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceShareArn")]
    public string? ResourceShareArn { get; init; }

    /// <summary>
    /// The Amazon Web Services Resource Access Manager status of association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceShareStatus")]
    public string? ResourceShareStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
