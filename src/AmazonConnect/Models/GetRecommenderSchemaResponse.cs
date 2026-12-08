using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetRecommenderSchemaResponse
{
    /// <summary>
    /// The name of the recommender schema.
    /// </summary>
    [JsonPropertyName("RecommenderSchemaName")]
    public required string RecommenderSchemaName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map of dataset type to column definitions included in the schema.
    /// </summary>
    [JsonPropertyName("Fields")]
    public required IReadOnlyDictionary<string, JsonElement> Fields
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The timestamp of when the recommender schema was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The status of the recommender schema.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAmazonConnectServiceRecommenderSchemasApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetRecommenderSchemaResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommenderSchemaName.ValueEquals(other.RecommenderSchemaName)
            && Fields.ValueEquals(other.Fields)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Status.ValueEquals(other.Status)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommenderSchemaName);
        hash.AddValue(Fields);
        hash.AddValue(CreatedAt);
        hash.AddValue(Status);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
