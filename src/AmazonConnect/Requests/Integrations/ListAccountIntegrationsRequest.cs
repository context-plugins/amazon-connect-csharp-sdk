using AmazonConnect.Models;

namespace AmazonConnect.Requests.Integrations;

/// <summary>
/// The inputs of the ListAccountIntegrations operation.
/// </summary>
public sealed record ListAccountIntegrationsRequest
{
    /// <summary>
    /// The pagination token from the previous ListAccountIntegrations API call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects returned per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Boolean to indicate if hidden integration should be returned. Defaults to False.
    /// </summary>
    public bool? IncludeHidden { get; init; }

    public IntegrationsRequest? Body { get; init; }
}
