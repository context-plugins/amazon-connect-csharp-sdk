namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the DescribeVocabulary operation.
/// </summary>
public sealed record DescribeVocabularyRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the custom vocabulary.
    /// </summary>
    public required string VocabularyId { get; init; }
}
