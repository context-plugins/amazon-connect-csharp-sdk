using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchWorkspaces operation.
/// </summary>
public sealed record SearchWorkspacesOperationRequest
{
    public SearchWorkspacesRequest? Body { get; init; }
}
