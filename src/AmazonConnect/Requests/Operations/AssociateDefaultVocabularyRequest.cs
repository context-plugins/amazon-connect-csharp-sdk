using AmazonConnect.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the AssociateDefaultVocabulary operation.
/// </summary>
public sealed record AssociateDefaultVocabularyRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The language code of the vocabulary entries. For a list of languages and their corresponding language codes, see What is Amazon Transcribe?
    /// </summary>
    public required LanguageCodeAssociateDefaultVocabulary LanguageCode { get; init; }

    public DefaultVocabularyRequest? Body { get; init; }
}
