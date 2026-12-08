namespace AmazonConnect.Requests.Dataintegrations;

/// <summary>
/// The inputs of the GetDataIntegration operation.
/// </summary>
public sealed record GetDataIntegrationRequest
{
    /// <summary>
    /// A unique identifier.
    /// </summary>
    public required string Identifier { get; init; }
}
