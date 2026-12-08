using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ApproximateDriftedResourceCount
{
    /// <summary>
    /// The Amazon Web Services Region that the count applies to.
    /// </summary>
    [JsonPropertyName("Region")]
    public required string Region
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The approximate number of resources of the requested type that are not yet in sync in the Region. A value of zero means the resources are in sync.
    /// </summary>
    [JsonPropertyName("Count")]
    public required int Count { get; init; }

    /// <summary>
    /// The time, in Unix epoch time, when the count was last calculated.
    /// </summary>
    [JsonPropertyName("Timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
