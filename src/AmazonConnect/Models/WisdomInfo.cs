using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record WisdomInfo
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Wisdom session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionArn")]
    public string? SessionArn { get; init; }

    /// <summary>
    /// The array of AI agents involved in the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AiAgents")]
    public IReadOnlyList<AiAgentInfo>? AiAgents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WisdomInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionArn.ValueEquals(other.SessionArn)
            && AiAgents.ValueEquals(other.AiAgents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionArn);
        hash.AddValue(AiAgents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
