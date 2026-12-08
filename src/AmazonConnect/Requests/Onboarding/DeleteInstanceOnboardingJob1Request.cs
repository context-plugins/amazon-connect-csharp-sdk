namespace AmazonConnect.Requests.Onboarding;

/// <summary>
/// The inputs of the DeleteInstanceOnboardingJob1 operation.
/// </summary>
public sealed record DeleteInstanceOnboardingJob1Request
{
    public required string ConnectInstanceId { get; init; }
}
