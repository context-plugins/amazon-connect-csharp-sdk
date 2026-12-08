using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record BatchCreateRelatedItemSuccessEntry
{
    [JsonPropertyName("caseIdentifier")]
    public required CaseIdentifier CaseIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the related item.
    /// </summary>
    [JsonPropertyName("relatedItemId")]
    public required string RelatedItemId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the related item.
    /// </summary>
    [JsonPropertyName("relatedItemArn")]
    public required string RelatedItemArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
