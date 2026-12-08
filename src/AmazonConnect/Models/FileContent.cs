using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record FileContent
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of a File in Connect Customer.
    /// </summary>
    [JsonPropertyName("fileArn")]
    public required string FileArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
