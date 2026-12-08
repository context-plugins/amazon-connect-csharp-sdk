using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record V2CampaignsCommunicationTimeRequest
{
    [JsonPropertyName("communicationTimeConfig")]
    public required CommunicationTimeConfig CommunicationTimeConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
