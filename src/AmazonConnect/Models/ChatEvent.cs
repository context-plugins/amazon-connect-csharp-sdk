using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ChatEvent
{
    /// <summary>
    /// Type of chat integration event.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeChatEvent Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of content. This is required when Type is MESSAGE or EVENT. For allowed message content types, see the ContentType parameter in the SendMessage topic in the Connect Customer Participant Service API Reference. For allowed event content types, see the ContentType parameter in the SendEvent topic in the Connect Customer Participant Service API Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentType")]
    public string? ContentType { get; init; }

    /// <summary>
    /// Content of the message or event. This is required when Type is MESSAGE and for certain ContentTypes when Type is EVENT. For allowed message content, see the Content parameter in the SendMessage topic in the Connect Customer Participant Service API Reference. For allowed event content, see the Content parameter in the SendEvent topic in the Connect Customer Participant Service API Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Content")]
    public string? Content { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
