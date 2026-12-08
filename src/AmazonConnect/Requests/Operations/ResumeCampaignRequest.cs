namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ResumeCampaign operation.
/// </summary>
public sealed record ResumeCampaignRequest
{
    public required string Id { get; init; }
}
