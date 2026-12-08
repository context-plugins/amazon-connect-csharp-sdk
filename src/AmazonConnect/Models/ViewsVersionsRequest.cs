using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ViewsVersionsRequest
{
    /// <summary>
    /// The description for the version being published.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VersionDescription")]
    public string? VersionDescription { get; init; }

    /// <summary>
    /// Indicates the checksum value of the latest published view content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViewContentSha256")]
    public string? ViewContentSha256 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
