using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record VoiceCallEntryPointParameters
{
    /// <summary>
    /// The source phone number for the test.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePhoneNumber")]
    public string? SourcePhoneNumber { get; init; }

    /// <summary>
    /// The destination phone number for the test.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPhoneNumber")]
    public string? DestinationPhoneNumber { get; init; }

    /// <summary>
    /// The flow identifier for the test.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowId")]
    public string? FlowId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
