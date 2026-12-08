namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetEvaluationFormValidation operation.
/// </summary>
public sealed record GetEvaluationFormValidationRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the evaluation form.
    /// </summary>
    public required string EvaluationFormId { get; init; }

    /// <summary>
    /// The version of the evaluation form to retrieve validation results for.
    /// </summary>
    public int? Version { get; init; }
}
