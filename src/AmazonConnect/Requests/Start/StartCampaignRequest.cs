namespace AmazonConnect.Requests.Start;

/// <summary>
/// The inputs of the StartCampaign operation.
/// </summary>
public sealed record StartCampaignRequest
{
    public required string Id { get; init; }
}
