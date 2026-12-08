using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchEvaluationForms operation.
/// </summary>
public sealed record SearchEvaluationFormsOperationRequest
{
    public SearchEvaluationFormsRequest? Body { get; init; }
}
