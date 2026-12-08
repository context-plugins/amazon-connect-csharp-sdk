using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateOutboundEmailContactMessage operation.
/// </summary>
public sealed record UpdateOutboundEmailContactMessageRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the contact in this instance of Connect Customer.
    /// </summary>
    public required string ContactId { get; init; }

    public InstancesContactsOutboundEmailMessageRequest? Body { get; init; }
}
