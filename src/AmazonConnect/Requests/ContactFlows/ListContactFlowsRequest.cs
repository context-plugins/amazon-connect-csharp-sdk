using System.Collections.Generic;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.ContactFlows;

/// <summary>
/// The inputs of the ListContactFlows operation.
/// </summary>
public sealed record ListContactFlowsRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The type of flow.
    /// </summary>
    public IReadOnlyList<ContactFlowTypeListContactFlows>? ContactFlowTypes { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page. The default MaxResult size is 100.
    /// </summary>
    public int? MaxResults { get; init; }
}
