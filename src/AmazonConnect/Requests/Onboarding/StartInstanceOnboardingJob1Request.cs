using AmazonConnect.Models;

namespace AmazonConnect.Requests.Onboarding;

/// <summary>
/// The inputs of the StartInstanceOnboardingJob1 operation.
/// </summary>
public sealed record StartInstanceOnboardingJob1Request
{
    public required string ConnectInstanceId { get; init; }

    public V2ConnectInstanceOnboardingRequest? Body { get; init; }
}
