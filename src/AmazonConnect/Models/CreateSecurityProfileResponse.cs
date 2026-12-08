using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateSecurityProfileResponse
{
    /// <summary>
    /// The identifier for the security profle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityProfileId")]
    public string? SecurityProfileId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityProfileArn")]
    public string? SecurityProfileArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
