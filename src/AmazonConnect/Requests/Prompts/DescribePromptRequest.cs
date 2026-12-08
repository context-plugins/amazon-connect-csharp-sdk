namespace AmazonConnect.Requests.Prompts;

/// <summary>
/// The inputs of the DescribePrompt operation.
/// </summary>
public sealed record DescribePromptRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// A unique identifier for the prompt.
    /// </summary>
    public required string PromptId { get; init; }
}
