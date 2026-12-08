using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record IncrementalPullConfig
{
    /// <summary>
    /// A field that specifies the date time or timestamp field as the criteria to use when importing incremental records from the source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatetimeTypeFieldName")]
    public string? DatetimeTypeFieldName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
