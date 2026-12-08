using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateCampaignChannelSubtypeConfig operation.
/// </summary>
public sealed record UpdateCampaignChannelSubtypeConfigRequest
{
    public required string Id { get; init; }

    public V2CampaignsChannelSubtypeConfigRequest? Body { get; init; }
}
