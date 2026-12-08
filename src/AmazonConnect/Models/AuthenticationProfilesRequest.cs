using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AuthenticationProfilesRequest
{
    /// <summary>
    /// The name for the authentication profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description for the authentication profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of IP address range strings that are allowed to access the instance. For more information on how to configure IP addresses, seeConfigure session timeouts in the Connect Customer Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedIps")]
    public IReadOnlyList<string>? AllowedIps { get; init; }

    /// <summary>
    /// A list of IP address range strings that are blocked from accessing the instance. For more information on how to configure IP addresses, For more information on how to configure IP addresses, see Configure IP-based access control in the Connect Customer Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedIps")]
    public IReadOnlyList<string>? BlockedIps { get; init; }

    /// <summary>
    /// The short lived session duration configuration for users logged in to Connect Customer, in minutes. This value determines the maximum possible time before an agent is authenticated. For more information, For more information on how to configure IP addresses, see Configure session timeouts in the Connect Customer Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeriodicSessionDuration")]
    public int? PeriodicSessionDuration { get; init; }

    /// <summary>
    /// The period, in minutes, before an agent is automatically signed out of the contact center when they go inactive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionInactivityDuration")]
    public int? SessionInactivityDuration { get; init; }

    /// <summary>
    /// Determines if automatic logout on user inactivity is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionInactivityHandlingEnabled")]
    public bool? SessionInactivityHandlingEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthenticationProfilesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && AllowedIps.ValueEquals(other.AllowedIps)
            && BlockedIps.ValueEquals(other.BlockedIps)
            && PeriodicSessionDuration.ValueEquals(other.PeriodicSessionDuration)
            && SessionInactivityDuration.ValueEquals(other.SessionInactivityDuration)
            && SessionInactivityHandlingEnabled.ValueEquals(other.SessionInactivityHandlingEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(AllowedIps);
        hash.AddValue(BlockedIps);
        hash.AddValue(PeriodicSessionDuration);
        hash.AddValue(SessionInactivityDuration);
        hash.AddValue(SessionInactivityHandlingEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
