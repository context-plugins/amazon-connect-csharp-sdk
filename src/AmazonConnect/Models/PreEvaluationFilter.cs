using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record PreEvaluationFilter
{
    /// <summary>
    /// The type of resource to filter on. Valid values: CONTACT - Filter on attributes of the contact, such as tags assigned to the contact. CONTACT_EVALUATION - Filter on attributes of the contact evaluation, such as tags assigned to the contact evaluation, for rules triggered on the OnContactEvaluationSubmit event source.
    /// </summary>
    [JsonPropertyName("ResourceType")]
    public required ResourceTypePreEvaluationFilter ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of filter to apply. Valid values: TAG.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("FilterType")]
    public string FilterType { get; private init; } = "TAG";

    /// <summary>
    /// The key of the attribute to filter on. For tag filters, this is the tag key.
    /// </summary>
    [JsonPropertyName("FilterKey")]
    public required string FilterKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value to match against. For tag filters, this is the tag value.
    /// </summary>
    [JsonPropertyName("FilterValue")]
    public required string FilterValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The comparison operator for the filter condition. Valid values: EQUALS.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("Operator")]
    public string Operator { get; private init; } = "EQUALS";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
