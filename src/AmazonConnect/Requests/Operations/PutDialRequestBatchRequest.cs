using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the PutDialRequestBatch operation.
/// </summary>
public sealed record PutDialRequestBatchRequest
{
    public required string Id { get; init; }

    public CampaignsDialRequestsRequest? Body { get; init; }
}
