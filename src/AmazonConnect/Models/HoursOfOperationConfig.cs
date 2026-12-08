using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record HoursOfOperationConfig
{
    /// <summary>
    /// The day that the hours of operation applies to.
    /// </summary>
    [JsonPropertyName("Day")]
    public required Day Day
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("StartTime")]
    public required HoursOfOperationTimeSlice StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("EndTime")]
    public required HoursOfOperationTimeSlice EndTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
