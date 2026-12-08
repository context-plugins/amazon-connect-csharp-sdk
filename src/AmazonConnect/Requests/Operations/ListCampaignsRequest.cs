using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListCampaigns operation.
/// </summary>
public sealed record ListCampaignsRequest
{
    public CampaignsSummaryRequest? Body { get; init; }
}
