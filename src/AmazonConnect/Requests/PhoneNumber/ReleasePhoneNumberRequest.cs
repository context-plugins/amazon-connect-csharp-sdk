namespace AmazonConnect.Requests.PhoneNumber;

/// <summary>
/// The inputs of the ReleasePhoneNumber operation.
/// </summary>
public sealed record ReleasePhoneNumberRequest
{
    /// <summary>
    /// A unique identifier for the phone number.
    /// </summary>
    public required string PhoneNumberId { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    public string? ClientToken { get; init; }
}
