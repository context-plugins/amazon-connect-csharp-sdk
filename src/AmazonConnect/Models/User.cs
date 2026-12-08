using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record User
{
    /// <summary>
    /// The identifier of the user account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The user name assigned to the user account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Username")]
    public string? Username { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityInfo")]
    public UserIdentityInfo? IdentityInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneConfig")]
    public UserPhoneConfig? PhoneConfig { get; init; }

    /// <summary>
    /// The identifier of the user account in the directory used for identity management.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryUserId")]
    public string? DirectoryUserId { get; init; }

    /// <summary>
    /// The identifiers of the security profiles for the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityProfileIds")]
    public IReadOnlyList<string>? SecurityProfileIds { get; init; }

    /// <summary>
    /// The identifier of the routing profile for the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingProfileId")]
    public string? RoutingProfileId { get; init; }

    /// <summary>
    /// The identifier of the hierarchy group for the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HierarchyGroupId")]
    public string? HierarchyGroupId { get; init; }

    /// <summary>
    /// The tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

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
    public IReadOnlyList<PhoneNumberConfigAmazonConnectServiceUsersApi>? PhoneNumberConfigs { get; init; }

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

    /// <summary>
    /// The timestamp when this resource was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where this resource was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedRegion")]
    public string? LastModifiedRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(User? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && Username.ValueEquals(other.Username)
            && IdentityInfo.ValueEquals(other.IdentityInfo)
            && PhoneConfig.ValueEquals(other.PhoneConfig)
            && DirectoryUserId.ValueEquals(other.DirectoryUserId)
            && SecurityProfileIds.ValueEquals(other.SecurityProfileIds)
            && RoutingProfileId.ValueEquals(other.RoutingProfileId)
            && HierarchyGroupId.ValueEquals(other.HierarchyGroupId)
            && Tags.ValueEquals(other.Tags)
            && AutoAcceptConfigs.ValueEquals(other.AutoAcceptConfigs)
            && AfterContactWorkConfigs.ValueEquals(other.AfterContactWorkConfigs)
            && PhoneNumberConfigs.ValueEquals(other.PhoneNumberConfigs)
            && PersistentConnectionConfigs.ValueEquals(other.PersistentConnectionConfigs)
            && VoiceEnhancementConfigs.ValueEquals(other.VoiceEnhancementConfigs)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(Username);
        hash.AddValue(IdentityInfo);
        hash.AddValue(PhoneConfig);
        hash.AddValue(DirectoryUserId);
        hash.AddValue(SecurityProfileIds);
        hash.AddValue(RoutingProfileId);
        hash.AddValue(HierarchyGroupId);
        hash.AddValue(Tags);
        hash.AddValue(AutoAcceptConfigs);
        hash.AddValue(AfterContactWorkConfigs);
        hash.AddValue(PhoneNumberConfigs);
        hash.AddValue(PersistentConnectionConfigs);
        hash.AddValue(VoiceEnhancementConfigs);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedRegion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
