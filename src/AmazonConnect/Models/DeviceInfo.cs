using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DeviceInfo
{
    /// <summary>
    /// Name of the platform that the participant used for the call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlatformName")]
    public string? PlatformName { get; init; }

    /// <summary>
    /// Version of the platform that the participant used for the call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlatformVersion")]
    public string? PlatformVersion { get; init; }

    /// <summary>
    /// Operating system that the participant used for the call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatingSystem")]
    public string? OperatingSystem { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
