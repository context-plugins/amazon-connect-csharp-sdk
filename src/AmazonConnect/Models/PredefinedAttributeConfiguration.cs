using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record PredefinedAttributeConfiguration
{
    /// <summary>
    /// When this parameter is set to true, Connect Customer enforces strict validation on the specific values, if the values are predefined in attributes. The contact will store only valid and predefined values for teh predefined attribute key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableValueValidationOnAssociation")]
    public bool? EnableValueValidationOnAssociation { get; init; }

    /// <summary>
    /// A boolean flag used to indicate whether a predefined attribute should be displayed in the Connect Customer admin website.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsReadOnly")]
    public bool? IsReadOnly { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
