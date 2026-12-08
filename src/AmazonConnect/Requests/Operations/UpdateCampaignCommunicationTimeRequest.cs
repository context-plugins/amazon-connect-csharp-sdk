using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateCampaignCommunicationTime operation.
/// </summary>
public sealed record UpdateCampaignCommunicationTimeRequest
{
    public required string Id { get; init; }

    public V2CampaignsCommunicationTimeRequest? Body { get; init; }
}
