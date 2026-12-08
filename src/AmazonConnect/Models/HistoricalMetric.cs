using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record HistoricalMetric
{
    /// <summary>
    /// The name of the metric. Following is a list of each supported metric mapped to the UI name, linked to a detailed description in the Connect Customer Administrator Guide. ABANDON_TIME Unit: SECONDS Statistic: AVG UI name: Average queue abandon time AFTER_CONTACT_WORK_TIME Unit: SECONDS Statistic: AVG UI name: After contact work time API_CONTACTS_HANDLED Unit: COUNT Statistic: SUM UI name: API contacts handled AVG_HOLD_TIME Unit: SECONDS Statistic: AVG UI name: Average customer hold time CALLBACK_CONTACTS_HANDLED Unit: COUNT Statistic: SUM UI name: Callback contacts handled CONTACTS_ABANDONED Un
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public NameHistoricalMetric? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Threshold")]
    public Threshold? Threshold { get; init; }

    /// <summary>
    /// The statistic for the metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Statistic")]
    public StatisticAmazonConnectServiceMetricsApi? Statistic { get; init; }

    /// <summary>
    /// The unit for the metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unit")]
    public UnitHistoricalMetric? Unit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
