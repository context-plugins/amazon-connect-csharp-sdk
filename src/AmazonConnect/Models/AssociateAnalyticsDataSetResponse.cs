using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AssociateAnalyticsDataSetResponse
{
    /// <summary>
    /// The identifier of the dataset that was associated.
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
    /// The Resource Access Manager share ID that is generated.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
