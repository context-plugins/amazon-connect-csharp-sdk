using AmazonConnect.Models;

namespace AmazonConnect.Requests.PhoneNumber;

/// <summary>
/// The inputs of the ListPhoneNumbersV2 operation.
/// </summary>
public sealed record ListPhoneNumbersV2Request
{
    public PhoneNumberListRequest? Body { get; init; }
}
