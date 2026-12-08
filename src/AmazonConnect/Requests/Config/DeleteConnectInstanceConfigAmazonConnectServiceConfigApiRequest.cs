namespace AmazonConnect.Requests.Config;

/// <summary>
/// The inputs of the DeleteConnectInstanceConfigAmazonConnectServiceConfigApi operation.
/// </summary>
public sealed record DeleteConnectInstanceConfigAmazonConnectServiceConfigApiRequest
{
    public required string ConnectInstanceId { get; init; }

    public string? CampaignDeletionPolicy { get; init; }
}
