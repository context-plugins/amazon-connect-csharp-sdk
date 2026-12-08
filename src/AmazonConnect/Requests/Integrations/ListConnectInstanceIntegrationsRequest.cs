namespace AmazonConnect.Requests.Integrations;

/// <summary>
/// The inputs of the ListConnectInstanceIntegrations operation.
/// </summary>
public sealed record ListConnectInstanceIntegrationsRequest
{
    public required string ConnectInstanceId { get; init; }

    public int? MaxResults { get; init; }

    public string? NextToken { get; init; }
}
