namespace AmazonConnect.Requests.Campaigns;

/// <summary>
/// The inputs of the DeleteCampaign1 operation.
/// </summary>
public sealed record DeleteCampaign1Request
{
    public required string Id { get; init; }
}
