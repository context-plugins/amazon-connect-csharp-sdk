using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateContactFlowResponse
{
    /// <summary>
    /// The identifier of the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactFlowId")]
    public string? ContactFlowId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactFlowArn")]
    public string? ContactFlowArn { get; init; }

    /// <summary>
    /// Indicates the checksum value of the latest published flow content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowContentSha256")]
    public string? FlowContentSha256 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
