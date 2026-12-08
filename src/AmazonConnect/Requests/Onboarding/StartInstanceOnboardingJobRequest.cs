using AmazonConnect.Models;

namespace AmazonConnect.Requests.Onboarding;

/// <summary>
/// The inputs of the StartInstanceOnboardingJob operation.
/// </summary>
public sealed record StartInstanceOnboardingJobRequest
{
    public required string ConnectInstanceId { get; init; }

    public ConnectInstanceOnboardingRequest? Body { get; init; }
}
