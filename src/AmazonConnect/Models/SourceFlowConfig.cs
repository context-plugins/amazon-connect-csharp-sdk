using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record SourceFlowConfig
{
    /// <summary>
    /// The name of the AppFlow connector profile. This name must be unique for each connector profile in the AWS account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectorProfileName")]
    public string? ConnectorProfileName { get; init; }

    /// <summary>
    /// The type of connector, such as Salesforce, Marketo, and so on.
    /// </summary>
    [JsonPropertyName("ConnectorType")]
    public required ConnectorType ConnectorType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncrementalPullConfig")]
    public IncrementalPullConfig? IncrementalPullConfig { get; init; }

    [JsonPropertyName("SourceConnectorProperties")]
    public required SourceConnectorProperties SourceConnectorProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
