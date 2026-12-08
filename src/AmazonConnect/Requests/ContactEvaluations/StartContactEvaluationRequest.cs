using AmazonConnect.Models;

namespace AmazonConnect.Requests.ContactEvaluations;

/// <summary>
/// The inputs of the StartContactEvaluation operation.
/// </summary>
public sealed record StartContactEvaluationRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public ContactEvaluationsRequestStartContactEvaluation? Body { get; init; }
}
