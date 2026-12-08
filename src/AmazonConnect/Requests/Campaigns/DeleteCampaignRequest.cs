namespace AmazonConnect.Requests.Campaigns;

/// <summary>
/// The inputs of the DeleteCampaign operation.
/// </summary>
public sealed record DeleteCampaignRequest
{
    public required string Id { get; init; }
}
