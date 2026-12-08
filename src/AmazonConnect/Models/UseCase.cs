using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record UseCase
{
    /// <summary>
    /// The identifier for the use case.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseCaseId")]
    public string? UseCaseId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the use case.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseCaseArn")]
    public string? UseCaseArn { get; init; }

    /// <summary>
    /// The type of use case to associate to the integration association. Each integration association can have only one of each use case type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseCaseType")]
    public UseCaseType? UseCaseType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
