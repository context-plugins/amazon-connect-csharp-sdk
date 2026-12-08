using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record WhatsAppOutboundConfig
{
    [JsonPropertyName("connectSourcePhoneNumberArn")]
    public required string ConnectSourcePhoneNumberArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("wisdomTemplateArn")]
    public required string WisdomTemplateArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
