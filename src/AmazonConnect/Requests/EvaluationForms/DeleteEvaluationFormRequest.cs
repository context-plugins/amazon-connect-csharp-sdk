namespace AmazonConnect.Requests.EvaluationForms;

/// <summary>
/// The inputs of the DeleteEvaluationForm operation.
/// </summary>
public sealed record DeleteEvaluationFormRequest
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
    /// The unique identifier for the evaluation form.
    /// </summary>
    public int? Version { get; init; }
}
