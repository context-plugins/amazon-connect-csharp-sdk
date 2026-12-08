namespace AmazonConnect.Requests.Onboarding;

/// <summary>
/// The inputs of the GetInstanceOnboardingJobStatus operation.
/// </summary>
public sealed record GetInstanceOnboardingJobStatusRequest
{
    public required string ConnectInstanceId { get; init; }
}
