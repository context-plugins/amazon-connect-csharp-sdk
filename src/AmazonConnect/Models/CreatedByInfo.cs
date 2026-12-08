using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record CreatedByInfo
{
    /// <summary>
    /// An agent ARN representing a connect user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectUserArn")]
    public string? ConnectUserArn { get; init; }

    /// <summary>
    /// STS or IAM ARN representing the identity of API Caller. SDK users cannot populate this and this value is calculated automatically if ConnectUserArn is not provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AWSIdentityArn")]
    public string? AwsIdentityArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
