using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreatePersistentContactAssociationResponse
{
    /// <summary>
    /// The contactId from which a persistent chat session is started. This field is populated only for persistent chat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContinuedFromContactId")]
    public string? ContinuedFromContactId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
