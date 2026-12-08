using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactAssistantRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    [JsonPropertyName("InstanceId")]
    public required string InstanceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("AiAgent")]
    public required AiAgentInput AiAgent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ParticipantDetails")]
    public required ParticipantDetails ParticipantDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitialMessage")]
    public ChatMessage? InitialMessage { get; init; }

    /// <summary>
    /// A map of key-value pairs to associate with the contact. We make these attributes available to flows as standard contact attributes. You can provide up to 32,768 UTF-8 bytes across all key-value pairs for each contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersistentChat")]
    public PersistentChat? PersistentChat { get; init; }

    /// <summary>
    /// The identifier of an Connect Customer contact related to the new assistant contact. You cannot provide both RelatedContactId and PersistentChat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedContactId")]
    public string? RelatedContactId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactAssistantRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceId.ValueEquals(other.InstanceId)
            && AiAgent.ValueEquals(other.AiAgent)
            && ParticipantDetails.ValueEquals(other.ParticipantDetails)
            && InitialMessage.ValueEquals(other.InitialMessage)
            && Attributes.ValueEquals(other.Attributes)
            && ClientToken.ValueEquals(other.ClientToken)
            && PersistentChat.ValueEquals(other.PersistentChat)
            && RelatedContactId.ValueEquals(other.RelatedContactId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceId);
        hash.AddValue(AiAgent);
        hash.AddValue(ParticipantDetails);
        hash.AddValue(InitialMessage);
        hash.AddValue(Attributes);
        hash.AddValue(ClientToken);
        hash.AddValue(PersistentChat);
        hash.AddValue(RelatedContactId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
