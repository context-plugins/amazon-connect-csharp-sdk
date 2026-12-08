using AmazonConnect.Models;

namespace AmazonConnect.Requests.CommunicationLimitsApi;

/// <summary>
/// The inputs of the PutInstanceCommunicationLimits operation.
/// </summary>
public sealed record PutInstanceCommunicationLimitsRequest
{
    public required string ConnectInstanceId { get; init; }

    public V2ConnectInstanceCommunicationLimitsRequest? Body { get; init; }
}
