using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateCampaignSource operation.
/// </summary>
public sealed record UpdateCampaignSourceRequest
{
    public required string Id { get; init; }

    public V2CampaignsSourceRequest? Body { get; init; }
}
