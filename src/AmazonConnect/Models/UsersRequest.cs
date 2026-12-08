using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UsersRequest
{
    /// <summary>
    /// The user name for the account. For instances not using SAML for identity management, the user name can include up to 20 characters. If you are using SAML for identity management, the user name can include up to 64 characters from [a-zA-Z0-9_-.\@]+. Username can include @ only if used in an email format. For example: Correct: testuser Correct: testuser@example.com Incorrect: testuser@example
    /// </summary>
    [JsonPropertyName("Username")]
    public required string Username
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The password for the user account. A password is required if you are using Connect Customer for identity management. Otherwise, it is an error to include a password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Password")]
    public string? Password { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityInfo")]
    public UserIdentityInfo? IdentityInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneConfig")]
    public UserPhoneConfig? PhoneConfig { get; init; }

    /// <summary>
    /// The identifier of the user account in the directory used for identity management. If Connect Customer cannot access the directory, you can specify this identifier to authenticate users. If you include the identifier, we assume that Connect Customer cannot access the directory. Otherwise, the identity information is used to authenticate users from your directory. This parameter is required if you are using an existing directory for identity management in Connect Customer when Connect Customer cannot access your directory to authenticate users. If you are using SAML for identity management and i
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryUserId")]
    public string? DirectoryUserId { get; init; }

    /// <summary>
    /// The identifier of the security profile for the user.
    /// </summary>
    [JsonPropertyName("SecurityProfileIds")]
    public required IReadOnlyList<string> SecurityProfileIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the routing profile for the user.
    /// </summary>
    [JsonPropertyName("RoutingProfileId")]
    public required string RoutingProfileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the hierarchy group for the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HierarchyGroupId")]
    public string? HierarchyGroupId { get; init; }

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
    /// The tags used to organize, track, or control access for this resource. For example, { "Tags": {"key1":"value1", "key2":"value2"} }.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UsersRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Username.ValueEquals(other.Username)
            && Password.ValueEquals(other.Password)
            && IdentityInfo.ValueEquals(other.IdentityInfo)
            && PhoneConfig.ValueEquals(other.PhoneConfig)
            && DirectoryUserId.ValueEquals(other.DirectoryUserId)
            && SecurityProfileIds.ValueEquals(other.SecurityProfileIds)
            && RoutingProfileId.ValueEquals(other.RoutingProfileId)
            && HierarchyGroupId.ValueEquals(other.HierarchyGroupId)
            && AutoAcceptConfigs.ValueEquals(other.AutoAcceptConfigs)
            && AfterContactWorkConfigs.ValueEquals(other.AfterContactWorkConfigs)
            && PhoneNumberConfigs.ValueEquals(other.PhoneNumberConfigs)
            && PersistentConnectionConfigs.ValueEquals(other.PersistentConnectionConfigs)
            && VoiceEnhancementConfigs.ValueEquals(other.VoiceEnhancementConfigs)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Username);
        hash.AddValue(Password);
        hash.AddValue(IdentityInfo);
        hash.AddValue(PhoneConfig);
        hash.AddValue(DirectoryUserId);
        hash.AddValue(SecurityProfileIds);
        hash.AddValue(RoutingProfileId);
        hash.AddValue(HierarchyGroupId);
        hash.AddValue(AutoAcceptConfigs);
        hash.AddValue(AfterContactWorkConfigs);
        hash.AddValue(PhoneNumberConfigs);
        hash.AddValue(PersistentConnectionConfigs);
        hash.AddValue(VoiceEnhancementConfigs);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
