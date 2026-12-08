using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the AssociateUserProficiencies operation.
/// </summary>
public sealed record AssociateUserProficienciesRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN of the instance).
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the user account.
    /// </summary>
    public required string UserId { get; init; }

    public UsersAssociateProficienciesRequest? Body { get; init; }
}
