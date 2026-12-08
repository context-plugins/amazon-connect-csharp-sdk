using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UpdateRecommenderResponse
{
    /// <summary>
    /// The name of the recommender that was updated.
    /// </summary>
    [JsonPropertyName("RecommenderName")]
    public required string RecommenderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
