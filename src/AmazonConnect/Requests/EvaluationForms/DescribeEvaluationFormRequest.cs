namespace AmazonConnect.Requests.EvaluationForms;

/// <summary>
/// The inputs of the DescribeEvaluationForm operation.
/// </summary>
public sealed record DescribeEvaluationFormRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// A unique identifier for the contact evaluation.
    /// </summary>
    public required string EvaluationFormId { get; init; }

    /// <summary>
    /// A version of the evaluation form.
    /// </summary>
    public int? Version { get; init; }
}
