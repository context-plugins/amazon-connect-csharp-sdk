using AmazonConnect.Models;

namespace AmazonConnect.Requests.Applications;

/// <summary>
/// The inputs of the UpdateApplication operation.
/// </summary>
public sealed record UpdateApplicationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Application.
    /// </summary>
    public required string Arn { get; init; }

    public ApplicationsRequestUpdateApplication? Body { get; init; }
}
