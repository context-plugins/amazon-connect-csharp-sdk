using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record CreateRecommenderSchemaResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the recommender schema.
    /// </summary>
    [JsonPropertyName("RecommenderSchemaArn")]
    public required string RecommenderSchemaArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    /// <summary>
    /// The tags used to organize, track, or control access for this resource.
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

    public virtual bool Equals(CreateRecommenderSchemaResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommenderSchemaArn.ValueEquals(other.RecommenderSchemaArn)
            && RecommenderSchemaName.ValueEquals(other.RecommenderSchemaName)
            && Fields.ValueEquals(other.Fields)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommenderSchemaArn);
        hash.AddValue(RecommenderSchemaName);
        hash.AddValue(Fields);
        hash.AddValue(CreatedAt);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
