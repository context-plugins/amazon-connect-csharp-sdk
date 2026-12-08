using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateCampaignFlowAssociation operation.
/// </summary>
public sealed record UpdateCampaignFlowAssociationRequest
{
    public required string Id { get; init; }

    public V2CampaignsFlowRequest? Body { get; init; }
}
