using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record SecurityProfile
{
    /// <summary>
    /// The identifier for the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The organization resource identifier for the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationResourceId")]
    public string? OrganizationResourceId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The name for the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityProfileName")]
    public string? SecurityProfileName { get; init; }

    /// <summary>
    /// The description of the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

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
    /// The list of tags that a security profile uses to restrict access to resources in Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedAccessControlTags")]
    public IReadOnlyDictionary<string, string>? AllowedAccessControlTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The list of resources that a security profile applies tag restrictions to in Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagRestrictedResources")]
    public IReadOnlyList<string>? TagRestrictedResources { get; init; }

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

    /// <summary>
    /// The list of resources that a security profile applies hierarchy restrictions to in Connect Customer. Following are acceptable ResourceNames: User.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HierarchyRestrictedResources")]
    public IReadOnlyList<string>? HierarchyRestrictedResources { get; init; }

    /// <summary>
    /// The identifier of the hierarchy group that a security profile uses to restrict access to resources in Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedAccessControlHierarchyGroupId")]
    public string? AllowedAccessControlHierarchyGroupId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GranularAccessControlConfiguration")]
    public GranularAccessControlConfiguration? GranularAccessControlConfiguration { get; init; }

    /// <summary>
    /// The type of the security profile: AWS_MANAGED or CUSTOMER_MANAGED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAwsmanaged? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SecurityProfile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && OrganizationResourceId.ValueEquals(other.OrganizationResourceId)
            && Arn.ValueEquals(other.Arn)
            && SecurityProfileName.ValueEquals(other.SecurityProfileName)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && AllowedAccessControlTags.ValueEquals(other.AllowedAccessControlTags)
            && TagRestrictedResources.ValueEquals(other.TagRestrictedResources)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
            && HierarchyRestrictedResources.ValueEquals(other.HierarchyRestrictedResources)
            && AllowedAccessControlHierarchyGroupId.ValueEquals(other.AllowedAccessControlHierarchyGroupId)
            && GranularAccessControlConfiguration.ValueEquals(other.GranularAccessControlConfiguration)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(OrganizationResourceId);
        hash.AddValue(Arn);
        hash.AddValue(SecurityProfileName);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(AllowedAccessControlTags);
        hash.AddValue(TagRestrictedResources);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedRegion);
        hash.AddValue(HierarchyRestrictedResources);
        hash.AddValue(AllowedAccessControlHierarchyGroupId);
        hash.AddValue(GranularAccessControlConfiguration);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
