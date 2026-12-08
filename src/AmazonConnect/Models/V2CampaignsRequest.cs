using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record V2CampaignsRequest
{
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("connectInstanceId")]
    public required string ConnectInstanceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("channelSubtypeConfig")]
    public ChannelSubtypeConfig? ChannelSubtypeConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public Source? Source { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectCampaignFlowArn")]
    public string? ConnectCampaignFlowArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public Schedule? Schedule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entryLimitsConfig")]
    public EntryLimitsConfig? EntryLimitsConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("communicationTimeConfig")]
    public CommunicationTimeConfig? CommunicationTimeConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("communicationLimitsOverride")]
    public CommunicationLimitsConfig? CommunicationLimitsOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2CampaignsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ConnectInstanceId.ValueEquals(other.ConnectInstanceId)
            && ChannelSubtypeConfig.ValueEquals(other.ChannelSubtypeConfig)
            && Type.ValueEquals(other.Type)
            && Source.ValueEquals(other.Source)
            && ConnectCampaignFlowArn.ValueEquals(other.ConnectCampaignFlowArn)
            && Schedule.ValueEquals(other.Schedule)
            && EntryLimitsConfig.ValueEquals(other.EntryLimitsConfig)
            && CommunicationTimeConfig.ValueEquals(other.CommunicationTimeConfig)
            && CommunicationLimitsOverride.ValueEquals(other.CommunicationLimitsOverride)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ConnectInstanceId);
        hash.AddValue(ChannelSubtypeConfig);
        hash.AddValue(Type);
        hash.AddValue(Source);
        hash.AddValue(ConnectCampaignFlowArn);
        hash.AddValue(Schedule);
        hash.AddValue(EntryLimitsConfig);
        hash.AddValue(CommunicationTimeConfig);
        hash.AddValue(CommunicationLimitsOverride);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
