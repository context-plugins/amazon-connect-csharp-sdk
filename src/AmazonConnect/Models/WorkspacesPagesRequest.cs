using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record WorkspacesPagesRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the view to associate with the page.
    /// </summary>
    [JsonPropertyName("ResourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The page identifier. Valid system pages include HOME and AGENT_EXPERIENCE. Custom pages cannot use the aws: or connect: prefixes.
    /// </summary>
    [JsonPropertyName("Page")]
    public required string Page
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL-friendly identifier for the page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Slug")]
    public string? Slug { get; init; }

    /// <summary>
    /// A JSON string containing input parameters for the view, validated against the view's input schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputData")]
    public string? InputData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
