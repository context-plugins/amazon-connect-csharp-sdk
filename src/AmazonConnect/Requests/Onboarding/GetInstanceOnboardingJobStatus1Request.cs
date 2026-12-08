namespace AmazonConnect.Requests.Onboarding;

/// <summary>
/// The inputs of the GetInstanceOnboardingJobStatus1 operation.
/// </summary>
public sealed record GetInstanceOnboardingJobStatus1Request
{
    public required string ConnectInstanceId { get; init; }
}
