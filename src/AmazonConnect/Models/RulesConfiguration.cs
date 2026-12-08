using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RulesConfiguration
{
    /// <summary>
    /// Controls whether Contact Lens rules are evaluated for the contact. Valid values: Enable | Disable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Behavior")]
    public BehaviorRulesConfiguration? Behavior { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
