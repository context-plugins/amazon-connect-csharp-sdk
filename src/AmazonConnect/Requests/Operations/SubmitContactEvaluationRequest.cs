using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SubmitContactEvaluation operation.
/// </summary>
public sealed record SubmitContactEvaluationRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// A unique identifier for the contact evaluation.
    /// </summary>
    public required string EvaluationId { get; init; }

    public ContactEvaluationsSubmitRequest? Body { get; init; }
}
