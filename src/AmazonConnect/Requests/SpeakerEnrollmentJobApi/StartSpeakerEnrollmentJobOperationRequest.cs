using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.SpeakerEnrollmentJobApi;

/// <summary>
/// The inputs of the StartSpeakerEnrollmentJob operation.
/// </summary>
public sealed record StartSpeakerEnrollmentJobOperationRequest
{
    public required XAmzTargetStartSpeakerEnrollmentJob XAmzTarget { get; init; }
}
