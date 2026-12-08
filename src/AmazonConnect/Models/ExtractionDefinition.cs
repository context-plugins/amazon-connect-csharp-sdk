using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ExtractionDefinition
{
    /// <summary>
    /// The name of the extraction definition.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the extraction definition.
    /// </summary>
    [JsonPropertyName("ExtractionDefinitionId")]
    public required string ExtractionDefinitionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the extraction definition.
    /// </summary>
    [JsonPropertyName("ExtractionDefinitionArn")]
    public required string ExtractionDefinitionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ExtractionConfiguration")]
    public required ExtractionConfiguration ExtractionConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Display")]
    public ExtractionDefinitionDisplay? Display { get; init; }

    /// <summary>
    /// The timestamp when the extraction definition was created.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// The timestamp when the extraction definition was last updated.
    /// </summary>
    [JsonPropertyName("LastUpdatedTime")]
    public required DateTimeOffset LastUpdatedTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who last updated the extraction definition.
    /// </summary>
    [JsonPropertyName("LastUpdatedBy")]
    public required string LastUpdatedBy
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

    public virtual bool Equals(ExtractionDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ExtractionDefinitionId.ValueEquals(other.ExtractionDefinitionId)
            && ExtractionDefinitionArn.ValueEquals(other.ExtractionDefinitionArn)
            && ExtractionConfiguration.ValueEquals(other.ExtractionConfiguration)
            && Display.ValueEquals(other.Display)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && LastUpdatedBy.ValueEquals(other.LastUpdatedBy)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ExtractionDefinitionId);
        hash.AddValue(ExtractionDefinitionArn);
        hash.AddValue(ExtractionConfiguration);
        hash.AddValue(Display);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(LastUpdatedBy);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
