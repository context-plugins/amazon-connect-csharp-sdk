using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record MessageProcessingMetadata
{
    /// <summary>
    /// The status of Message Processing for the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MessageProcessingStatus")]
    public MessageProcessingStatus? MessageProcessingStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
