using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EmailAttachment
{
    /// <summary>
    /// A case-sensitive name of the attached file being uploaded.
    /// </summary>
    [JsonPropertyName("FileName")]
    public required string FileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The pre-signed URLs for the S3 bucket where the email attachment is stored.
    /// </summary>
    [JsonPropertyName("S3Url")]
    public required string S3Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
