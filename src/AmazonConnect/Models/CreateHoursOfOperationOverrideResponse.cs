using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateHoursOfOperationOverrideResponse
{
    /// <summary>
    /// The identifier for the hours of operation override.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HoursOfOperationOverrideId")]
    public string? HoursOfOperationOverrideId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
