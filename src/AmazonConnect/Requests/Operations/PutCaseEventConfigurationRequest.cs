using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the PutCaseEventConfiguration operation.
/// </summary>
public sealed record PutCaseEventConfigurationRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public GetCaseEventConfigurationResponse? Body { get; init; }
}
