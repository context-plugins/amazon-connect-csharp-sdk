namespace AmazonConnect.Requests.CommunicationLimitsApi;

/// <summary>
/// The inputs of the GetInstanceCommunicationLimits operation.
/// </summary>
public sealed record GetInstanceCommunicationLimitsRequest
{
    public required string ConnectInstanceId { get; init; }
}
