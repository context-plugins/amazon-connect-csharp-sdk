using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchWorkspaceAssociations operation.
/// </summary>
public sealed record SearchWorkspaceAssociationsOperationRequest
{
    public SearchWorkspaceAssociationsRequest? Body { get; init; }
}
