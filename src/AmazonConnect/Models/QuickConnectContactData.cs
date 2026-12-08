using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record QuickConnectContactData
{
    /// <summary>
    /// The contact ID for quick connect contact data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactId")]
    public string? ContactId { get; init; }

    /// <summary>
    /// Timestamp when the quick connect contact was initiated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitiationTimestamp")]
    public DateTimeOffset? InitiationTimestamp { get; init; }

    /// <summary>
    /// The quick connect ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuickConnectId")]
    public string? QuickConnectId { get; init; }

    /// <summary>
    /// The name of the quick connect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuickConnectName")]
    public string? QuickConnectName { get; init; }

    /// <summary>
    /// The type of the quick connect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuickConnectType")]
    public QuickConnectTypeAmazonConnectServiceContactsApi? QuickConnectType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
