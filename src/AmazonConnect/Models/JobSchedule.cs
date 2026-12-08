using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record JobSchedule
{
    /// <summary>
    /// The day when the Identity Resolution Job should run every week.
    /// </summary>
    [JsonPropertyName("DayOfTheWeek")]
    public required DayOfTheWeek DayOfTheWeek
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the Identity Resolution Job should run every week.
    /// </summary>
    [JsonPropertyName("Time")]
    public required string Time
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
