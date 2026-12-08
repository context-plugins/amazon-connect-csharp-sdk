using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record MetricDefinitionAmazonConnectServiceOperationsApi
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the metric. May be qualified with $SAVED or $LATEST.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the metric.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the metric.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricCalculation")]
    public MetricCalculation? MetricCalculation { get; init; }

    /// <summary>
    /// The method used to create the metric. Valid values: SERVICE_LEVEL_BUILDER (created with the guided service-level experience) | METRIC_BUILDER (created with the free-form metric builder).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationMethod")]
    public CreationMethod? CreationMethod { get; init; }

    /// <summary>
    /// The publish status of the metric. Valid values: PUBLISHED | SAVED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusMetricDefinition? Status { get; init; }

    /// <summary>
    /// The type of the metric. Valid values: AWS_MANAGED | CUSTOMER_MANAGED.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeMetricDefinition Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display unit for the metric's data.
    /// </summary>
    [JsonPropertyName("Unit")]
    public required UnitInteger Unit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How an increase in the metric value should be interpreted. Valid values: POSITIVE, NEUTRAL, NEGATIVE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PositiveTrendIndicator")]
    public PositiveTrendIndicator? PositiveTrendIndicator { get; init; }

    /// <summary>
    /// The groupings available for this metric.
    /// </summary>
    [JsonPropertyName("Groupings")]
    public required IReadOnlyList<string> Groupings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The filters applied to the metric.
    /// </summary>
    [JsonPropertyName("Filters")]
    public required IReadOnlyList<AvailableFilterAmazonConnectServiceOperationsApi> Filters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The earliest time that can be queried for this metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EffectiveTime")]
    public DateTimeOffset? EffectiveTime { get; init; }

    /// <summary>
    /// The minimum interval, in seconds, between data refreshes for this metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshRate")]
    public int? RefreshRate { get; init; }

    /// <summary>
    /// The category of the metric.
    /// </summary>
    [JsonPropertyName("Category")]
    public required string Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The stat aggregations available for this metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedStats")]
    public IReadOnlyList<string>? SupportedStats { get; init; }

    /// <summary>
    /// The default stat aggregation for the metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultStat")]
    public string? DefaultStat { get; init; }

    /// <summary>
    /// Specifies whether the metric can be used inside aggregating statistical functions (SUM, AVG, etc.) in custom metric calculations.
    /// </summary>
    [JsonPropertyName("SupportsPreaggregateCalculation")]
    public required bool SupportsPreaggregateCalculation { get; init; }

    /// <summary>
    /// Specifies whether the metric can be used as a component of custom metrics.
    /// </summary>
    [JsonPropertyName("SupportsCustomCalculation")]
    public required bool SupportsCustomCalculation { get; init; }

    /// <summary>
    /// The primary event source for the metric data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryEventSource")]
    public string? PrimaryEventSource { get; init; }

    /// <summary>
    /// The timestamp type that determines where the metric appears on a time series.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryEventSourceEffectiveTimestampType")]
    public string? PrimaryEventSourceEffectiveTimestampType { get; init; }

    /// <summary>
    /// The timestamp of when the metric was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTime")]
    public DateTimeOffset? CreatedTime { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedUser")]
    public CreatedByInfo? CreatedUser { get; init; }

    /// <summary>
    /// The region where the metric was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedRegion")]
    public string? LastModifiedRegion { get; init; }

    /// <summary>
    /// The timestamp of when the metric was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedUser")]
    public CreatedByInfo? LastModifiedUser { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource. For example, { "Tags": {"key1":"value1", "key2":"value2"} }.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricDefinitionAmazonConnectServiceOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && MetricCalculation.ValueEquals(other.MetricCalculation)
            && CreationMethod.ValueEquals(other.CreationMethod)
            && Status.ValueEquals(other.Status)
            && Type.ValueEquals(other.Type)
            && Unit.ValueEquals(other.Unit)
            && PositiveTrendIndicator.ValueEquals(other.PositiveTrendIndicator)
            && Groupings.ValueEquals(other.Groupings)
            && Filters.ValueEquals(other.Filters)
            && EffectiveTime.ValueEquals(other.EffectiveTime)
            && RefreshRate.ValueEquals(other.RefreshRate)
            && Category.ValueEquals(other.Category)
            && SupportedStats.ValueEquals(other.SupportedStats)
            && DefaultStat.ValueEquals(other.DefaultStat)
            && SupportsPreaggregateCalculation.ValueEquals(other.SupportsPreaggregateCalculation)
            && SupportsCustomCalculation.ValueEquals(other.SupportsCustomCalculation)
            && PrimaryEventSource.ValueEquals(other.PrimaryEventSource)
            && PrimaryEventSourceEffectiveTimestampType.ValueEquals(other.PrimaryEventSourceEffectiveTimestampType)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && CreatedUser.ValueEquals(other.CreatedUser)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedUser.ValueEquals(other.LastModifiedUser)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(MetricCalculation);
        hash.AddValue(CreationMethod);
        hash.AddValue(Status);
        hash.AddValue(Type);
        hash.AddValue(Unit);
        hash.AddValue(PositiveTrendIndicator);
        hash.AddValue(Groupings);
        hash.AddValue(Filters);
        hash.AddValue(EffectiveTime);
        hash.AddValue(RefreshRate);
        hash.AddValue(Category);
        hash.AddValue(SupportedStats);
        hash.AddValue(DefaultStat);
        hash.AddValue(SupportsPreaggregateCalculation);
        hash.AddValue(SupportsCustomCalculation);
        hash.AddValue(PrimaryEventSource);
        hash.AddValue(PrimaryEventSourceEffectiveTimestampType);
        hash.AddValue(CreatedTime);
        hash.AddValue(CreatedUser);
        hash.AddValue(LastModifiedRegion);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedUser);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
