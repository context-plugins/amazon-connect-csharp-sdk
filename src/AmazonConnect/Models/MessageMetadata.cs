using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record MessageMetadata
{
    /// <summary>
    /// The identifier of the message that contains the metadata information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MessageId")]
    public string? MessageId { get; init; }

    /// <summary>
    /// The list of receipt information for a message for different recipients.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Receipts")]
    public IReadOnlyList<Receipt>? Receipts { get; init; }

    /// <summary>
    /// The status of Message Processing for the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MessageProcessingStatus")]
    public MessageProcessingStatus? MessageProcessingStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MessageMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MessageId.ValueEquals(other.MessageId)
            && Receipts.ValueEquals(other.Receipts)
            && MessageProcessingStatus.ValueEquals(other.MessageProcessingStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MessageId);
        hash.AddValue(Receipts);
        hash.AddValue(MessageProcessingStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
