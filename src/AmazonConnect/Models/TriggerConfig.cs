using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record TriggerConfig
{
    /// <summary>
    /// Specifies the type of flow trigger. It can be OnDemand, Scheduled, or Event.
    /// </summary>
    [JsonPropertyName("TriggerType")]
    public required TriggerType TriggerType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TriggerProperties")]
    public TriggerProperties? TriggerProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
