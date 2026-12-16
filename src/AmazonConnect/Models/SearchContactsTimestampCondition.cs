using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record SearchContactsTimestampCondition
{
    /// <summary>
    /// Type of the timestamps to use for the filter.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeSearchContactsTimestampCondition Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Condition of the timestamp on the contact.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("ConditionType")]
    public string ConditionType { get; private init; } = "NOT_EXISTS";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
