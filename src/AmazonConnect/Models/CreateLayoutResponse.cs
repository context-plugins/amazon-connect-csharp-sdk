using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateLayoutResponse
{
    /// <summary>
    /// The unique identifier of the layout.
    /// </summary>
    [JsonPropertyName("layoutId")]
    public required string LayoutId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the newly created layout.
    /// </summary>
    [JsonPropertyName("layoutArn")]
    public required string LayoutArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
