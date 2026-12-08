namespace AmazonConnect.Requests.Integrations;

/// <summary>
/// The inputs of the ListIntegrations operation.
/// </summary>
public sealed record ListIntegrationsRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The pagination token from the previous ListIntegrations API call.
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
}
