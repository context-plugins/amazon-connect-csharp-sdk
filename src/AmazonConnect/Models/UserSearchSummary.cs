using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UserSearchSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The directory identifier of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryUserId")]
    public string? DirectoryUserId { get; init; }

    /// <summary>
    /// The identifier of the user's hierarchy group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HierarchyGroupId")]
    public string? HierarchyGroupId { get; init; }

    /// <summary>
    /// The identifier of the user's summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityInfo")]
    public UserIdentityInfoLite? IdentityInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneConfig")]
    public UserPhoneConfig? PhoneConfig { get; init; }

    /// <summary>
    /// The identifier of the user's routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingProfileId")]
    public string? RoutingProfileId { get; init; }

    /// <summary>
    /// The identifiers of the user's security profiles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityProfileIds")]
    public IReadOnlyList<string>? SecurityProfileIds { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource. For example, { "Tags": {"key1":"value1", "key2":"value2"} }.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Username")]
    public string? Username { get; init; }

    /// <summary>
    /// The list of auto-accept configuration settings for each channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoAcceptConfigs")]
    public IReadOnlyList<AutoAcceptConfig>? AutoAcceptConfigs { get; init; }

    /// <summary>
    /// The list of after contact work (ACW) timeout configuration settings for each channel.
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

    public virtual bool Equals(UserSearchSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && DirectoryUserId.ValueEquals(other.DirectoryUserId)
            && HierarchyGroupId.ValueEquals(other.HierarchyGroupId)
            && Id.ValueEquals(other.Id)
            && IdentityInfo.ValueEquals(other.IdentityInfo)
            && PhoneConfig.ValueEquals(other.PhoneConfig)
            && RoutingProfileId.ValueEquals(other.RoutingProfileId)
            && SecurityProfileIds.ValueEquals(other.SecurityProfileIds)
            && Tags.ValueEquals(other.Tags)
            && Username.ValueEquals(other.Username)
            && AutoAcceptConfigs.ValueEquals(other.AutoAcceptConfigs)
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
        hash.AddValue(Arn);
        hash.AddValue(DirectoryUserId);
        hash.AddValue(HierarchyGroupId);
        hash.AddValue(Id);
        hash.AddValue(IdentityInfo);
        hash.AddValue(PhoneConfig);
        hash.AddValue(RoutingProfileId);
        hash.AddValue(SecurityProfileIds);
        hash.AddValue(Tags);
        hash.AddValue(Username);
        hash.AddValue(AutoAcceptConfigs);
        hash.AddValue(AfterContactWorkConfigs);
        hash.AddValue(PhoneNumberConfigs);
        hash.AddValue(PersistentConnectionConfigs);
        hash.AddValue(VoiceEnhancementConfigs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
