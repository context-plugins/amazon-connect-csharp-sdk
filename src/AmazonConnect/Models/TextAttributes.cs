using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record TextAttributes
{
    /// <summary>
    /// Attribute that defines rendering component and validation.
    /// </summary>
    [JsonPropertyName("isMultiline")]
    public required bool IsMultiline { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
