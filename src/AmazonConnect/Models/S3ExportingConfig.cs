using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record S3ExportingConfig
{
    /// <summary>
    /// The name of the S3 bucket where Identity Resolution Jobs write result files.
    /// </summary>
    [JsonPropertyName("S3BucketName")]
    public required string S3BucketName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The S3 key name of the location where Identity Resolution Jobs write result files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3KeyName")]
    public string? S3KeyName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
