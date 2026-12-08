using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ListProfileObjectTypeTemplateItem
{
    /// <summary>
    /// A unique identifier for the object template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateId")]
    public string? TemplateId { get; init; }

    /// <summary>
    /// The name of the source of the object template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceName")]
    public string? SourceName { get; init; }

    /// <summary>
    /// The source of the object template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceObject")]
    public string? SourceObject { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
