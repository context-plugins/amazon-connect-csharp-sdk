using AmazonConnect.Models;

namespace AmazonConnect.Requests.ContactEvaluations;

/// <summary>
/// The inputs of the UpdateContactEvaluation operation.
/// </summary>
public sealed record UpdateContactEvaluationRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// A unique identifier for the contact evaluation.
    /// </summary>
    public required string EvaluationId { get; init; }

    public ContactEvaluationsRequest? Body { get; init; }
}
