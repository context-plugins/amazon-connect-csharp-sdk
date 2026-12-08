using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the AssociateLambdaFunction operation.
/// </summary>
public sealed record AssociateLambdaFunctionRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public InstanceLambdaFunctionRequest? Body { get; init; }
}
