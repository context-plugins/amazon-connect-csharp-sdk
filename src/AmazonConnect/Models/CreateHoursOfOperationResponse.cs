using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateHoursOfOperationResponse
{
    /// <summary>
    /// The identifier for the hours of operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HoursOfOperationId")]
    public string? HoursOfOperationId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the hours of operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HoursOfOperationArn")]
    public string? HoursOfOperationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
