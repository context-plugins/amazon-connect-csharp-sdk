namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetCaseEventConfiguration operation.
/// </summary>
public sealed record GetCaseEventConfigurationRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }
}
