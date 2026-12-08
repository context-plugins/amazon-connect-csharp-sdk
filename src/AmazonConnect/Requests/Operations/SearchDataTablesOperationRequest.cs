using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchDataTables operation.
/// </summary>
public sealed record SearchDataTablesOperationRequest
{
    public SearchDataTablesRequest? Body { get; init; }
}
