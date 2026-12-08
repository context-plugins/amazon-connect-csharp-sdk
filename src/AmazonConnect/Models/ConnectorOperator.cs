using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ConnectorOperator
{
    /// <summary>
    /// The operation to be performed on the provided Marketo source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marketo")]
    public Marketo? Marketo { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Amazon S3 source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3")]
    public S3? S3 { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Salesforce source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Salesforce")]
    public Salesforce? Salesforce { get; init; }

    /// <summary>
    /// The operation to be performed on the provided ServiceNow source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceNow")]
    public ServiceNow? ServiceNow { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Zendesk source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Zendesk")]
    public Zendesk? Zendesk { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
