using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record SecurityProfilesRequest
{
    /// <summary>
    /// The name of the security profile.
    /// </summary>
    [JsonPropertyName("SecurityProfileName")]
    public required string SecurityProfileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Permissions assigned to the security profile. For a list of valid permissions, see List of security profile permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Permissions")]
    public IReadOnlyList<string>? Permissions { get; init; }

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
    /// The list of resources that a security profile applies tag restrictions to in Connect Customer. For a list of Connect Customer resources that you can tag, see Add tags to resources in Connect Customer in the Connect Customer Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagRestrictedResources")]
    public IReadOnlyList<string>? TagRestrictedResources { get; init; }

    /// <summary>
    /// A list of third-party applications or MCP Servers that the security profile will give access to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Applications")]
    public IReadOnlyList<Application>? Applications { get; init; }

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

    /// <summary>
    /// A list of Flow Modules an AI Agent can invoke as a tool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedFlowModules")]
    public IReadOnlyList<FlowModule>? AllowedFlowModules { get; init; }

    /// <summary>
    /// A list of AI agents that the security profile will give access to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedAIAgents")]
    public IReadOnlyList<AiAgent>? AllowedAiAgents { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GranularAccessControlConfiguration")]
    public GranularAccessControlConfiguration? GranularAccessControlConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SecurityProfilesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityProfileName.ValueEquals(other.SecurityProfileName)
            && Description.ValueEquals(other.Description)
            && Permissions.ValueEquals(other.Permissions)
            && Tags.ValueEquals(other.Tags)
            && AllowedAccessControlTags.ValueEquals(other.AllowedAccessControlTags)
            && TagRestrictedResources.ValueEquals(other.TagRestrictedResources)
            && Applications.ValueEquals(other.Applications)
            && HierarchyRestrictedResources.ValueEquals(other.HierarchyRestrictedResources)
            && AllowedAccessControlHierarchyGroupId.ValueEquals(other.AllowedAccessControlHierarchyGroupId)
            && AllowedFlowModules.ValueEquals(other.AllowedFlowModules)
            && AllowedAiAgents.ValueEquals(other.AllowedAiAgents)
            && GranularAccessControlConfiguration.ValueEquals(other.GranularAccessControlConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityProfileName);
        hash.AddValue(Description);
        hash.AddValue(Permissions);
        hash.AddValue(Tags);
        hash.AddValue(AllowedAccessControlTags);
        hash.AddValue(TagRestrictedResources);
        hash.AddValue(Applications);
        hash.AddValue(HierarchyRestrictedResources);
        hash.AddValue(AllowedAccessControlHierarchyGroupId);
        hash.AddValue(AllowedFlowModules);
        hash.AddValue(AllowedAiAgents);
        hash.AddValue(GranularAccessControlConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
