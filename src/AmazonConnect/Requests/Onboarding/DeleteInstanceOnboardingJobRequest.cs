namespace AmazonConnect.Requests.Onboarding;

/// <summary>
/// The inputs of the DeleteInstanceOnboardingJob operation.
/// </summary>
public sealed record DeleteInstanceOnboardingJobRequest
{
    public required string ConnectInstanceId { get; init; }
}
