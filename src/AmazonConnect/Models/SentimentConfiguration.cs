using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record SentimentConfiguration
{
    /// <summary>
    /// Controls whether sentiment analysis is applied to the analytics output. Valid values: Enable | Disable.
    /// </summary>
    [JsonPropertyName("Behavior")]
    public required BehaviorSentimentConfiguration Behavior
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
