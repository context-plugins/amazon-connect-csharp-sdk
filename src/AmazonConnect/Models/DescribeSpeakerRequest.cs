using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DescribeSpeakerRequest
{
    /// <summary>
    /// The identifier of the domain that contains the speaker.
    /// </summary>
    [JsonPropertyName("DomainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the speaker you are describing.
    /// </summary>
    [JsonPropertyName("SpeakerId")]
    public required string SpeakerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
