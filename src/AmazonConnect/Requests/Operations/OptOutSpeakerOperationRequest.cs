using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the OptOutSpeaker operation.
/// </summary>
public sealed record OptOutSpeakerOperationRequest
{
    public required XAmzTargetOptOutSpeaker XAmzTarget { get; init; }
}
