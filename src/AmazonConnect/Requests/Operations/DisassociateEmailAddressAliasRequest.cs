using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateEmailAddressAlias operation.
/// </summary>
public sealed record DisassociateEmailAddressAliasRequest
{
    /// <summary>
    /// The identifier of the email address.
    /// </summary>
    public required string EmailAddressId { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public EmailAddressesDisassociateAliasRequest? Body { get; init; }
}
