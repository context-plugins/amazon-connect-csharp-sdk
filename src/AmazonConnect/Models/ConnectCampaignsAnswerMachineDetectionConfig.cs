using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ConnectCampaignsAnswerMachineDetectionConfig
{
    /// <summary>
    /// Enable or disable answering machine detection
    /// </summary>
    [JsonPropertyName("enableAnswerMachineDetection")]
    public required bool EnableAnswerMachineDetection { get; init; }

    /// <summary>
    /// Enable or disable await answer machine prompt
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awaitAnswerMachinePrompt")]
    public bool? AwaitAnswerMachinePrompt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
