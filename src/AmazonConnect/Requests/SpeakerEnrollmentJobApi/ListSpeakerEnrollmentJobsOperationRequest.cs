using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.SpeakerEnrollmentJobApi;

/// <summary>
/// The inputs of the ListSpeakerEnrollmentJobs operation.
/// </summary>
public sealed record ListSpeakerEnrollmentJobsOperationRequest
{
    public required XAmzTargetListSpeakerEnrollmentJobs XAmzTarget { get; init; }
}
