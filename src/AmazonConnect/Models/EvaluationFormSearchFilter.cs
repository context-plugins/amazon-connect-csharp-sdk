using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormSearchFilter
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeFilter")]
    public ControlPlaneAttributeFilter? AttributeFilter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
