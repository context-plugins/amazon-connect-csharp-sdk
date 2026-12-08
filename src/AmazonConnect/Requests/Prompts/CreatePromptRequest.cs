using AmazonConnect.Models;

namespace AmazonConnect.Requests.Prompts;

/// <summary>
/// The inputs of the CreatePrompt operation.
/// </summary>
public sealed record CreatePromptRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public PromptsRequest? Body { get; init; }
}
