using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record PaletteNavigation
{
    /// <summary>
    /// The background color of the navigation area.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Background")]
    public string? Background { get; init; }

    /// <summary>
    /// The background color when hovering over navigation text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TextBackgroundHover")]
    public string? TextBackgroundHover { get; init; }

    /// <summary>
    /// The background color for active navigation items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TextBackgroundActive")]
    public string? TextBackgroundActive { get; init; }

    /// <summary>
    /// The text color in the navigation area.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Text")]
    public string? Text { get; init; }

    /// <summary>
    /// The text color when hovering over navigation items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TextHover")]
    public string? TextHover { get; init; }

    /// <summary>
    /// The text color for active navigation items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TextActive")]
    public string? TextActive { get; init; }

    /// <summary>
    /// Whether to invert the colors of action buttons in the navigation area.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvertActionsColors")]
    public bool? InvertActionsColors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
