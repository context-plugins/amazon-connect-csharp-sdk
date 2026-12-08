using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactParticipantRoleConfigRequest
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("ChannelConfiguration")]
    public required UpdateParticipantRoleConfigChannelInfo ChannelConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
