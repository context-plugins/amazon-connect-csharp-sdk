using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record V2ConnectInstanceCommunicationLimitsRequest
{
    [JsonPropertyName("communicationLimitsConfig")]
    public required InstanceCommunicationLimitsConfig CommunicationLimitsConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
