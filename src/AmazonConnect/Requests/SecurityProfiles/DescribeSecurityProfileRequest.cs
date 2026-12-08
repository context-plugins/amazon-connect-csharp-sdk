namespace AmazonConnect.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the DescribeSecurityProfile operation.
/// </summary>
public sealed record DescribeSecurityProfileRequest
{
    /// <summary>
    /// The identifier for the security profle.
    /// </summary>
    public required string SecurityProfileId { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }
}
