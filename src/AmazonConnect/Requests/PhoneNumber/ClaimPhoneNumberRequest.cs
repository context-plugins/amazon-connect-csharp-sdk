using AmazonConnect.Models;

namespace AmazonConnect.Requests.PhoneNumber;

/// <summary>
/// The inputs of the ClaimPhoneNumber operation.
/// </summary>
public sealed record ClaimPhoneNumberRequest
{
    public PhoneNumberClaimRequest? Body { get; init; }
}
