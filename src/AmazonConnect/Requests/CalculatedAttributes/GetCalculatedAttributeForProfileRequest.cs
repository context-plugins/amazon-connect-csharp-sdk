namespace AmazonConnect.Requests.CalculatedAttributes;

/// <summary>
/// The inputs of the GetCalculatedAttributeForProfile operation.
/// </summary>
public sealed record GetCalculatedAttributeForProfileRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique identifier of a customer profile.
    /// </summary>
    public required string ProfileId { get; init; }

    /// <summary>
    /// The unique name of the calculated attribute.
    /// </summary>
    public required string CalculatedAttributeName { get; init; }
}
