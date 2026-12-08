using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AnalyticsConfiguration
{
    [JsonPropertyName("LanguageConfiguration")]
    public required LanguageConfiguration LanguageConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("RedactionConfiguration")]
    public required RedactionConfiguration RedactionConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("SentimentConfiguration")]
    public required SentimentConfiguration SentimentConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("SummaryConfiguration")]
    public required SummaryConfiguration SummaryConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("RulesConfiguration")]
    public required RulesConfiguration RulesConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
