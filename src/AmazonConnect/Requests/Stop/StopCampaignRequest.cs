namespace AmazonConnect.Requests.Stop;

/// <summary>
/// The inputs of the StopCampaign operation.
/// </summary>
public sealed record StopCampaignRequest
{
    public required string Id { get; init; }
}
