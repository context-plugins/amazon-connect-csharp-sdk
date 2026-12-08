using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListDefaultVocabularies operation.
/// </summary>
public sealed record ListDefaultVocabulariesRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public DefaultVocabularySummaryRequest? Body { get; init; }
}
