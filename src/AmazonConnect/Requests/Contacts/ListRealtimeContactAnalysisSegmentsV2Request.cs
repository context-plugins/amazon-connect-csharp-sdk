using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the ListRealtimeContactAnalysisSegmentsV2 operation.
/// </summary>
public sealed record ListRealtimeContactAnalysisSegmentsV2Request
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the contact in this instance of Connect Customer.
    /// </summary>
    public required string ContactId { get; init; }

    public ContactListRealTimeAnalysisSegmentsV2Request? Body { get; init; }
}
