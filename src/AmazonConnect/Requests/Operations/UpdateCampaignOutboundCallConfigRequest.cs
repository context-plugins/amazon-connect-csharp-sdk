using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateCampaignOutboundCallConfig operation.
/// </summary>
public sealed record UpdateCampaignOutboundCallConfigRequest
{
    public required string Id { get; init; }

    public CampaignsOutboundCallConfigRequest? Body { get; init; }
}
