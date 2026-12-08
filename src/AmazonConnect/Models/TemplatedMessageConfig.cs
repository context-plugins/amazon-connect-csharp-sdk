using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record TemplatedMessageConfig
{
    /// <summary>
    /// The identifier of the knowledge base. Can be either the ID or the ARN. URLs cannot contain the ARN.
    /// </summary>
    [JsonPropertyName("KnowledgeBaseId")]
    public required string KnowledgeBaseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the message template Id.
    /// </summary>
    [JsonPropertyName("MessageTemplateId")]
    public required string MessageTemplateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("TemplateAttributes")]
    public required TemplateAttributes TemplateAttributes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
