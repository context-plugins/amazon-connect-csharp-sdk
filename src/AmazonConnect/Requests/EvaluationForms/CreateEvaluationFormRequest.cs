using AmazonConnect.Models;

namespace AmazonConnect.Requests.EvaluationForms;

/// <summary>
/// The inputs of the CreateEvaluationForm operation.
/// </summary>
public sealed record CreateEvaluationFormRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public EvaluationFormsRequest? Body { get; init; }
}
