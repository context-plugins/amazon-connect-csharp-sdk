using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record QueuesHoursOfOperationRequest
{
    /// <summary>
    /// The identifier for the hours of operation.
    /// </summary>
    [JsonPropertyName("HoursOfOperationId")]
    public required string HoursOfOperationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
