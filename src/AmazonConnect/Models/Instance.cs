using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record Instance
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The identity management type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityManagementType")]
    public IdentityManagementType? IdentityManagementType { get; init; }

    /// <summary>
    /// The alias of instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceAlias")]
    public string? InstanceAlias { get; init; }

    /// <summary>
    /// When the instance was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTime")]
    public DateTimeOffset? CreatedTime { get; init; }

    /// <summary>
    /// The service role of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceRole")]
    public string? ServiceRole { get; init; }

    /// <summary>
    /// The state of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceStatus")]
    public InstanceStatus? InstanceStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public InstanceStatusReason? StatusReason { get; init; }

    /// <summary>
    /// Whether inbound calls are enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InboundCallsEnabled")]
    public bool? InboundCallsEnabled { get; init; }

    /// <summary>
    /// Whether outbound calls are enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutboundCallsEnabled")]
    public bool? OutboundCallsEnabled { get; init; }

    /// <summary>
    /// This URL allows contact center users to access the Connect Customer admin website.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceAccessUrl")]
    public string? InstanceAccessUrl { get; init; }

    /// <summary>
    /// The tags of an instance.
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

    public virtual bool Equals(Instance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && IdentityManagementType.ValueEquals(other.IdentityManagementType)
            && InstanceAlias.ValueEquals(other.InstanceAlias)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && ServiceRole.ValueEquals(other.ServiceRole)
            && InstanceStatus.ValueEquals(other.InstanceStatus)
            && StatusReason.ValueEquals(other.StatusReason)
            && InboundCallsEnabled.ValueEquals(other.InboundCallsEnabled)
            && OutboundCallsEnabled.ValueEquals(other.OutboundCallsEnabled)
            && InstanceAccessUrl.ValueEquals(other.InstanceAccessUrl)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(IdentityManagementType);
        hash.AddValue(InstanceAlias);
        hash.AddValue(CreatedTime);
        hash.AddValue(ServiceRole);
        hash.AddValue(InstanceStatus);
        hash.AddValue(StatusReason);
        hash.AddValue(InboundCallsEnabled);
        hash.AddValue(OutboundCallsEnabled);
        hash.AddValue(InstanceAccessUrl);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
