using AmazonConnect.Models;

namespace AmazonConnect.Requests.PhoneNumber;

/// <summary>
/// The inputs of the UpdatePhoneNumber operation.
/// </summary>
public sealed record UpdatePhoneNumberRequest
{
    /// <summary>
    /// A unique identifier for the phone number.
    /// </summary>
    public required string PhoneNumberId { get; init; }

    public PhoneNumberRequest? Body { get; init; }
}
