namespace AmazonConnect.Requests.PhoneNumber;

/// <summary>
/// The inputs of the DescribePhoneNumber operation.
/// </summary>
public sealed record DescribePhoneNumberRequest
{
    /// <summary>
    /// A unique identifier for the phone number.
    /// </summary>
    public required string PhoneNumberId { get; init; }
}
