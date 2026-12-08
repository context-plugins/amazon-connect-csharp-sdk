using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record OutboundEmailConfig
{
    /// <summary>
    /// The identifier of the email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutboundEmailAddressId")]
    public string? OutboundEmailAddressId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
