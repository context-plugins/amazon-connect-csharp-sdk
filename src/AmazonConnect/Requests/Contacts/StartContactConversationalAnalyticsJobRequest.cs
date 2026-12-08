using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartContactConversationalAnalyticsJob operation.
/// </summary>
public sealed record StartContactConversationalAnalyticsJobRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the contact in this instance of Connect Customer.
    /// </summary>
    public required string ContactId { get; init; }

    public ContactStartConversationalAnalyticsJobRequest? Body { get; init; }
}
