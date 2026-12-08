namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the DeleteCampaignEntryLimits operation.
/// </summary>
public sealed record DeleteCampaignEntryLimitsRequest
{
    public required string Id { get; init; }
}
