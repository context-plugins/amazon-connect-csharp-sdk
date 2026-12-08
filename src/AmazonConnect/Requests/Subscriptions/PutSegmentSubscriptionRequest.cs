using AmazonConnect.Models;

namespace AmazonConnect.Requests.Subscriptions;

/// <summary>
/// The inputs of the PutSegmentSubscription operation.
/// </summary>
public sealed record PutSegmentSubscriptionRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the segment definition.
    /// </summary>
    public required string SegmentDefinitionName { get; init; }

    public DomainsSegmentDefinitionsSubscriptionsRequest? Body { get; init; }
}
