using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.SpeakerApi;

/// <summary>
/// The inputs of the DescribeSpeaker operation.
/// </summary>
public sealed record DescribeSpeakerOperationRequest
{
    public required XAmzTargetDescribeSpeaker XAmzTarget { get; init; }
}
