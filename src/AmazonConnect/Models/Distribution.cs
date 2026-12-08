using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record Distribution
{
    /// <summary>
    /// The Amazon Web Services Region where the traffic is distributed.
    /// </summary>
    [JsonPropertyName("Region")]
    public required string Region
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The percentage of the traffic that is distributed, in increments of 10.
    /// </summary>
    [JsonPropertyName("Percentage")]
    public required int Percentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
