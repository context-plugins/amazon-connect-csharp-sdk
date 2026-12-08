using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ProfileRecommenderConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventsConfig")]
    public EventsConfig? EventsConfig { get; init; }

    /// <summary>
    /// How often the recommender should retrain its model with new data. If set to 0, automatic retraining will not be enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrainingFrequency")]
    public int? TrainingFrequency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InferenceConfig")]
    public InferenceConfig? InferenceConfig { get; init; }

    /// <summary>
    /// A map of dataset type to a list of column names to train on. The _webAnalytics and _catalogItem keys are supported. The column names must be a subset of the columns defined in the recommender schema. If not specified, all columns in the schema are used for training. The following columns are always included in training and do not need to be specified: Item.Id, EventTimestamp, and EventType for _webAnalytics; Id for _catalogItem. Mutually exclusive with ExcludedColumns — both cannot be specified in the same request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludedColumns")]
    public IReadOnlyDictionary<string, JsonElement>? IncludedColumns
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A map of dataset type to a list of column names to exclude from training. The _webAnalytics and _catalogItem keys are supported. The column names must be valid columns defined in the recommender schema. All columns in the schema except the listed columns will be used for training. The following columns are mandatory and cannot be excluded: Item.Id, EventTimestamp, and EventType for _webAnalytics; Id for _catalogItem. Mutually exclusive with IncludedColumns — both cannot be specified in the same request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludedColumns")]
    public IReadOnlyDictionary<string, JsonElement>? ExcludedColumns
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiversityConfig")]
    public DiversityConfig? DiversityConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProfileRecommenderConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventsConfig.ValueEquals(other.EventsConfig)
            && TrainingFrequency.ValueEquals(other.TrainingFrequency)
            && InferenceConfig.ValueEquals(other.InferenceConfig)
            && IncludedColumns.ValueEquals(other.IncludedColumns)
            && ExcludedColumns.ValueEquals(other.ExcludedColumns)
            && DiversityConfig.ValueEquals(other.DiversityConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventsConfig);
        hash.AddValue(TrainingFrequency);
        hash.AddValue(InferenceConfig);
        hash.AddValue(IncludedColumns);
        hash.AddValue(ExcludedColumns);
        hash.AddValue(DiversityConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
