using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.SpeakerEnrollmentJobApi;

/// <summary>
/// The inputs of the DescribeSpeakerEnrollmentJob operation.
/// </summary>
public sealed record DescribeSpeakerEnrollmentJobOperationRequest
{
    public required XAmzTargetAmazonConnectServiceSpeakerEnrollmentJobApi XAmzTarget { get; init; }
}
