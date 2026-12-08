using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record HoursOfOperationsOverridesRequest
{
    /// <summary>
    /// The name of the hours of operation override.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the hours of operation override.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Configuration information for the hours of operation override: day, start time, and end time.
    /// </summary>
    [JsonPropertyName("Config")]
    public required IReadOnlyList<HoursOfOperationOverrideConfig> Config
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date from when the hours of operation override is effective.
    /// </summary>
    [JsonPropertyName("EffectiveFrom")]
    public required string EffectiveFrom
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date until when the hours of operation override is effective.
    /// </summary>
    [JsonPropertyName("EffectiveTill")]
    public required string EffectiveTill
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurrenceConfig")]
    public RecurrenceConfig? RecurrenceConfig { get; init; }

    /// <summary>
    /// Whether the override will be defined as a standard or as a recurring event. For more information about how override types are applied, see Build your list of overrides in the Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverrideType")]
    public OverrideTypeVariantNpoxky? OverrideType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HoursOfOperationsOverridesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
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
