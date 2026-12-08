using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record HoursOfOperationOverride
{
    /// <summary>
    /// The identifier for the hours of operation override.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HoursOfOperationOverrideId")]
    public string? HoursOfOperationOverrideId { get; init; }

    /// <summary>
    /// The identifier for the hours of operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HoursOfOperationId")]
    public string? HoursOfOperationId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the hours of operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HoursOfOperationArn")]
    public string? HoursOfOperationArn { get; init; }

    /// <summary>
    /// The name of the hours of operation override.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the hours of operation override.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Configuration information for the hours of operation override: day, start time, and end time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Config")]
    public IReadOnlyList<HoursOfOperationOverrideConfig>? Config { get; init; }

    /// <summary>
    /// The date from which the hours of operation override would be effective.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EffectiveFrom")]
    public string? EffectiveFrom { get; init; }

    /// <summary>
    /// The date until the hours of operation override is effective.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EffectiveTill")]
    public string? EffectiveTill { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurrenceConfig")]
    public RecurrenceConfig? RecurrenceConfig { get; init; }

    /// <summary>
    /// Whether the override will be defined as a standard or as a recurring event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverrideType")]
    public OverrideType? OverrideType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HoursOfOperationOverride? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HoursOfOperationOverrideId.ValueEquals(other.HoursOfOperationOverrideId)
            && HoursOfOperationId.ValueEquals(other.HoursOfOperationId)
            && HoursOfOperationArn.ValueEquals(other.HoursOfOperationArn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Config.ValueEquals(other.Config)
            && EffectiveFrom.ValueEquals(other.EffectiveFrom)
            && EffectiveTill.ValueEquals(other.EffectiveTill)
            && RecurrenceConfig.ValueEquals(other.RecurrenceConfig)
            && OverrideType.ValueEquals(other.OverrideType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HoursOfOperationOverrideId);
        hash.AddValue(HoursOfOperationId);
        hash.AddValue(HoursOfOperationArn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Config);
        hash.AddValue(EffectiveFrom);
        hash.AddValue(EffectiveTill);
        hash.AddValue(RecurrenceConfig);
        hash.AddValue(OverrideType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
