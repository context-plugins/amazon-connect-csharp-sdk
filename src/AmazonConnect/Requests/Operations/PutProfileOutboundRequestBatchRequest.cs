using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the PutProfileOutboundRequestBatch operation.
/// </summary>
public sealed record PutProfileOutboundRequestBatchRequest
{
    public required string Id { get; init; }

    public V2CampaignsProfileOutboundRequestsRequest? Body { get; init; }
}
