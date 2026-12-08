using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record InstanceRequest
{
    /// <summary>
    /// The idempotency token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The type of identity management for your Connect Customer users.
    /// </summary>
    [JsonPropertyName("IdentityManagementType")]
    public required IdentityManagementTypeInstanceRequest IdentityManagementType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name for your instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceAlias")]
    public string? InstanceAlias { get; init; }

    /// <summary>
    /// The identifier for the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryId")]
    public string? DirectoryId { get; init; }

    /// <summary>
    /// Your contact center handles incoming contacts.
    /// </summary>
    [JsonPropertyName("InboundCallsEnabled")]
    public required bool InboundCallsEnabled { get; init; }

    /// <summary>
    /// Your contact center allows outbound calls.
    /// </summary>
    [JsonPropertyName("OutboundCallsEnabled")]
    public required bool OutboundCallsEnabled { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource. For example, { "tags": {"key1":"value1", "key2":"value2"} }.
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

    public virtual bool Equals(InstanceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && IdentityManagementType.ValueEquals(other.IdentityManagementType)
            && InstanceAlias.ValueEquals(other.InstanceAlias)
            && DirectoryId.ValueEquals(other.DirectoryId)
            && InboundCallsEnabled.ValueEquals(other.InboundCallsEnabled)
            && OutboundCallsEnabled.ValueEquals(other.OutboundCallsEnabled)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(IdentityManagementType);
        hash.AddValue(InstanceAlias);
        hash.AddValue(DirectoryId);
        hash.AddValue(InboundCallsEnabled);
        hash.AddValue(OutboundCallsEnabled);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
