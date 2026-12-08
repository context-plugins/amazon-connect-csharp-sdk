namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the PauseCampaign operation.
/// </summary>
public sealed record PauseCampaignRequest
{
    public required string Id { get; init; }
}
