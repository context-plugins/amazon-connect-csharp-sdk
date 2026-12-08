using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record Period
{
    /// <summary>
    /// The unit of time.
    /// </summary>
    [JsonPropertyName("Unit")]
    public required UnitAmazonConnectServiceEventTriggersApi Unit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The amount of time of the specified unit.
    /// </summary>
    [JsonPropertyName("Value")]
    public required int Value { get; init; }

    /// <summary>
    /// The maximum allowed number of destination invocations per profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxInvocationsPerProfile")]
    public int? MaxInvocationsPerProfile { get; init; }

    /// <summary>
    /// If set to true, there is no limit on the number of destination invocations per profile. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unlimited")]
    public bool? Unlimited { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
