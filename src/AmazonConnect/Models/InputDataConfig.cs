using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record InputDataConfig
{
    /// <summary>
    /// The S3 location for the input manifest file that contains the list of individual enrollment or registration job requests.
    /// </summary>
    [JsonPropertyName("S3Uri")]
    public required string S3Uri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
