using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record Receipt
{
    /// <summary>
    /// The time when the message was delivered to the recipient.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveredTimestamp")]
    public string? DeliveredTimestamp { get; init; }

    /// <summary>
    /// The time when the message was read by the recipient.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadTimestamp")]
    public string? ReadTimestamp { get; init; }

    /// <summary>
    /// The identifier of the recipient of the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipientParticipantId")]
    public string? RecipientParticipantId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
