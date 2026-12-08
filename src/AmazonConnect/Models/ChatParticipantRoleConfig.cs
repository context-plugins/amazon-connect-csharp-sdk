using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ChatParticipantRoleConfig
{
    /// <summary>
    /// A list of participant timers. You can specify any unique combination of role and timer type. Duplicate entries error out the request with a 400.
    /// </summary>
    [JsonPropertyName("ParticipantTimerConfigList")]
    public required IReadOnlyList<ParticipantTimerConfiguration> ParticipantTimerConfigList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ChatParticipantRoleConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParticipantTimerConfigList.ValueEquals(other.ParticipantTimerConfigList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParticipantTimerConfigList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
