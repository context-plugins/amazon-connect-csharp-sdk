namespace AmazonConnect.Requests.Campaigns;

/// <summary>
/// The inputs of the DescribeCampaign1 operation.
/// </summary>
public sealed record DescribeCampaign1Request
{
    public required string Id { get; init; }
}
