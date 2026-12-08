namespace AmazonConnect.Requests.Dataintegrations;

/// <summary>
/// The inputs of the DeleteDataIntegration operation.
/// </summary>
public sealed record DeleteDataIntegrationRequest
{
    /// <summary>
    /// A unique identifier for the DataIntegration.
    /// </summary>
    public required string DataIntegrationIdentifier { get; init; }
}
