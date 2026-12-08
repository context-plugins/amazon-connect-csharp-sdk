using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ViewsRequestUpdateViewContent
{
    /// <summary>
    /// Indicates the view status as either SAVED or PUBLISHED. The PUBLISHED status will initiate validation on the content.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusView Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Content")]
    public required ViewInputContent Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
