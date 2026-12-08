using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListCampaigns1 operation.
/// </summary>
public sealed record ListCampaigns1Request
{
    public V2CampaignsSummaryRequest? Body { get; init; }
}
