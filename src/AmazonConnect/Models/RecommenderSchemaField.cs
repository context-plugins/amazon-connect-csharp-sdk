using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RecommenderSchemaField
{
    /// <summary>
    /// The name of the target field in the dataset, such as Location.City or Attributes.MealTime.
    /// </summary>
    [JsonPropertyName("TargetFieldName")]
    public required string TargetFieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the column value. Valid values are String and Number. The default value is String.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentType")]
    public ContentTypeAmazonConnectServiceRecommenderSchemasApi? ContentType { get; init; }

    /// <summary>
    /// How the column is treated for model training. Valid values are CATEGORICAL and TEXTUAL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeatureType")]
    public FeatureTypeAmazonConnectServiceRecommenderSchemasApi? FeatureType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
