using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RelatedItemEventIncludedData
{
    /// <summary>
    /// Details of what related item data is published through the case event stream.
    /// </summary>
    [JsonPropertyName("includeContent")]
    public required bool IncludeContent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
