using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record StartAssistantContactResponse
{
    /// <summary>
    /// The identifier of the contact within the Connect Customer instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactId")]
    public string? ContactId { get; init; }

    /// <summary>
    /// The identifier of the chat participant. The participant identifier remains the same throughout the chat lifecycle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParticipantId")]
    public string? ParticipantId { get; init; }

    /// <summary>
    /// The token that the chat participant uses with the CreateParticipantConnection operation. The token remains valid for the lifetime of the chat participant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParticipantToken")]
    public string? ParticipantToken { get; init; }

    /// <summary>
    /// The identifier of the contact from which the chat continues, returned only for persistent chats.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContinuedFromContactId")]
    public string? ContinuedFromContactId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
