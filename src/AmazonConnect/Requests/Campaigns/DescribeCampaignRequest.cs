namespace AmazonConnect.Requests.Campaigns;

/// <summary>
/// The inputs of the DescribeCampaign operation.
/// </summary>
public sealed record DescribeCampaignRequest
{
    public required string Id { get; init; }
}
