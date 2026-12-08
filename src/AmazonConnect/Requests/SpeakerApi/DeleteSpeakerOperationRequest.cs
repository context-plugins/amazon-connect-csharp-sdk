using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.SpeakerApi;

/// <summary>
/// The inputs of the DeleteSpeaker operation.
/// </summary>
public sealed record DeleteSpeakerOperationRequest
{
    public required XAmzTargetAmazonConnectServiceSpeakerApi XAmzTarget { get; init; }
}
