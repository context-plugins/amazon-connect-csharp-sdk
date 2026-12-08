using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateRoutingProfileResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingProfileArn")]
    public string? RoutingProfileArn { get; init; }

    /// <summary>
    /// The identifier of the routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingProfileId")]
    public string? RoutingProfileId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
