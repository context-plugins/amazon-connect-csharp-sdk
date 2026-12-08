using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactLensSentimentConfiguration
{
    /// <summary>
    /// Specifies whether sentiment analysis is enabled for the contact. The default value is Disable. Valid values: Enable – Sentiment analysis is performed on the contact. Disable – Sentiment analysis is not performed on the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Behavior")]
    public string? Behavior { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
