using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EmailOutboundConfig
{
    [JsonPropertyName("connectSourceEmailAddress")]
    public required string ConnectSourceEmailAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceEmailAddressDisplayName")]
    public string? SourceEmailAddressDisplayName { get; init; }

    [JsonPropertyName("wisdomTemplateArn")]
    public required string WisdomTemplateArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
