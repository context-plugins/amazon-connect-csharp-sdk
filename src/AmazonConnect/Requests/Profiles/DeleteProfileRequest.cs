using AmazonConnect.Models;

namespace AmazonConnect.Requests.Profiles;

/// <summary>
/// The inputs of the DeleteProfile operation.
/// </summary>
public sealed record DeleteProfileRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public CreateProfileResponse? Body { get; init; }
}
