using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.IntegrationAssociations;

/// <summary>
/// The inputs of the ListIntegrationAssociations operation.
/// </summary>
public sealed record ListIntegrationAssociationsRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The integration type.
    /// </summary>
    public IntegrationTypeListIntegrationAssociations? IntegrationType { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the integration.
    /// </summary>
    public string? IntegrationArn { get; init; }
}
