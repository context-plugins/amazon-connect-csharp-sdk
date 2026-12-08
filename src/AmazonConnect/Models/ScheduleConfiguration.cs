using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ScheduleConfiguration
{
    /// <summary>
    /// The interval between scheduled executions.
    /// </summary>
    [JsonPropertyName("Interval")]
    public required int Interval { get; init; }

    /// <summary>
    /// The unit for the interval. The following are valid values: HOURLY: The interval is measured in hours.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unit")]
    public UnitAmazonConnectServiceSubscriptionsApi? Unit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
