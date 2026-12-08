using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the PutOutboundRequestBatch operation.
/// </summary>
public sealed record PutOutboundRequestBatchRequest
{
    public required string Id { get; init; }

    public V2CampaignsOutboundRequestsRequest? Body { get; init; }
}
