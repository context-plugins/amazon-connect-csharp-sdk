using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UsersConfigRequest
{
    /// <summary>
    /// The list of auto-accept configuration settings for each channel. When auto-accept is enabled for a channel, available agents are automatically connected to contacts from that channel without needing to manually accept. Auto-accept connects agents to contacts in less than one second.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoAcceptConfigs")]
    public IReadOnlyList<AutoAcceptConfig>? AutoAcceptConfigs { get; init; }

    /// <summary>
    /// The list of after contact work (ACW) timeout configuration settings for each channel. ACW timeout specifies how many seconds agents have for after contact work, such as entering notes about the contact. The minimum setting is 1 second, and the maximum is 2,000,000 seconds (24 days). Enter 0 for an indefinite amount of time, meaning agents must manually choose to end ACW.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AfterContactWorkConfigs")]
    public IReadOnlyList<AfterContactWorkConfigPerChannel>? AfterContactWorkConfigs { get; init; }

    /// <summary>
    /// The list of phone number configuration settings for each channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumberConfigs")]
    public IReadOnlyList<PhoneNumberConfig>? PhoneNumberConfigs { get; init; }

    /// <summary>
    /// The list of persistent connection configuration settings for each channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersistentConnectionConfigs")]
    public IReadOnlyList<PersistentConnectionConfig>? PersistentConnectionConfigs { get; init; }

    /// <summary>
    /// The list of voice enhancement configuration settings for each channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VoiceEnhancementConfigs")]
    public IReadOnlyList<VoiceEnhancementConfig>? VoiceEnhancementConfigs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UsersConfigRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutoAcceptConfigs.ValueEquals(other.AutoAcceptConfigs)
            && AfterContactWorkConfigs.ValueEquals(other.AfterContactWorkConfigs)
            && PhoneNumberConfigs.ValueEquals(other.PhoneNumberConfigs)
            && PersistentConnectionConfigs.ValueEquals(other.PersistentConnectionConfigs)
            && VoiceEnhancementConfigs.ValueEquals(other.VoiceEnhancementConfigs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutoAcceptConfigs);
        hash.AddValue(AfterContactWorkConfigs);
        hash.AddValue(PhoneNumberConfigs);
        hash.AddValue(PersistentConnectionConfigs);
        hash.AddValue(VoiceEnhancementConfigs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
