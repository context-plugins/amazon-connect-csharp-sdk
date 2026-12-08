using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record Item
{
    /// <summary>
    /// The time when the message or event was sent. It's specified in ISO 8601 format: yyyy-MM-ddThh:mm:ss.SSSZ. For example, 2019-11-08T02:41:28.172Z.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AbsoluteTime")]
    public string? AbsoluteTime { get; init; }

    /// <summary>
    /// The content of the message or event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Content")]
    public string? Content { get; init; }

    /// <summary>
    /// The type of content of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentType")]
    public string? ContentType { get; init; }

    /// <summary>
    /// The ID of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// Type of the item: message or event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeItem? Type { get; init; }

    /// <summary>
    /// The ID of the sender in the session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParticipantId")]
    public string? ParticipantId { get; init; }

    /// <summary>
    /// The chat display name of the sender.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// The role of the sender. For example, is it a customer, agent, or system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParticipantRole")]
    public ParticipantRoleAmazonConnectServiceParticipantApi? ParticipantRole { get; init; }

    /// <summary>
    /// Provides information about the attachments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attachments")]
    public IReadOnlyList<AttachmentItem>? Attachments { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MessageMetadata")]
    public MessageMetadata? MessageMetadata { get; init; }

    /// <summary>
    /// The contactId on which the transcript item was originally sent. This field is only populated for persistent chats when the transcript item is from the past chat session. For more information, see Enable persistent chat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedContactId")]
    public string? RelatedContactId { get; init; }

    /// <summary>
    /// The contactId on which the transcript item was originally sent. This field is populated only when the transcript item is from the current chat session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactId")]
    public string? ContactId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Item? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AbsoluteTime.ValueEquals(other.AbsoluteTime)
            && Content.ValueEquals(other.Content)
            && ContentType.ValueEquals(other.ContentType)
            && Id.ValueEquals(other.Id)
            && Type.ValueEquals(other.Type)
            && ParticipantId.ValueEquals(other.ParticipantId)
            && DisplayName.ValueEquals(other.DisplayName)
            && ParticipantRole.ValueEquals(other.ParticipantRole)
            && Attachments.ValueEquals(other.Attachments)
            && MessageMetadata.ValueEquals(other.MessageMetadata)
            && RelatedContactId.ValueEquals(other.RelatedContactId)
            && ContactId.ValueEquals(other.ContactId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AbsoluteTime);
        hash.AddValue(Content);
        hash.AddValue(ContentType);
        hash.AddValue(Id);
        hash.AddValue(Type);
        hash.AddValue(ParticipantId);
        hash.AddValue(DisplayName);
        hash.AddValue(ParticipantRole);
        hash.AddValue(Attachments);
        hash.AddValue(MessageMetadata);
        hash.AddValue(RelatedContactId);
        hash.AddValue(ContactId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
