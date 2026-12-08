using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EntryLimitsConfig
{
    /// <summary>
    /// Maximum number of times a participant can enter the campaign. A value of 0 indicates unlimited entries. Values of 1 or greater specify the exact number of entries allowed.
    /// </summary>
    [JsonPropertyName("maxEntryCount")]
    public required int MaxEntryCount { get; init; }

    /// <summary>
    /// Minimum time interval that must pass before a participant can enter the campaign again.
    /// </summary>
    [JsonPropertyName("minEntryInterval")]
    public required string MinEntryInterval
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
