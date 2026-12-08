namespace AmazonConnect.Requests.Applications;

/// <summary>
/// The inputs of the GetApplication operation.
/// </summary>
public sealed record GetApplicationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Application.
    /// </summary>
    public required string Arn { get; init; }
}
