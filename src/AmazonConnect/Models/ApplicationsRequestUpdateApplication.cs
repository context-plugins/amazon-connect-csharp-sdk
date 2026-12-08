using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ApplicationsRequestUpdateApplication
{
    /// <summary>
    /// The name of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationSourceConfig")]
    public ApplicationSourceConfig? ApplicationSourceConfig { get; init; }

    /// <summary>
    /// The events that the application subscribes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subscriptions")]
    public IReadOnlyList<Subscription>? Subscriptions { get; init; }

    /// <summary>
    /// The events that the application publishes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Publications")]
    public IReadOnlyList<Publication>? Publications { get; init; }

    /// <summary>
    /// The configuration of events or requests that the application has access to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Permissions")]
    public IReadOnlyList<string>? Permissions { get; init; }

    /// <summary>
    /// Indicates whether the application is a service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsService")]
    public bool? IsService { get; init; }

    /// <summary>
    /// The maximum time in milliseconds allowed to establish a connection with the workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitializationTimeout")]
    public int? InitializationTimeout { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationConfig")]
    public ApplicationConfig? ApplicationConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IframeConfig")]
    public IframeConfig? IframeConfig { get; init; }

    /// <summary>
    /// The type of application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationType")]
    public ApplicationType? ApplicationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthConfig")]
    public AuthConfig? AuthConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationsRequestUpdateApplication? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ApplicationSourceConfig.ValueEquals(other.ApplicationSourceConfig)
            && Subscriptions.ValueEquals(other.Subscriptions)
            && Publications.ValueEquals(other.Publications)
            && Permissions.ValueEquals(other.Permissions)
            && IsService.ValueEquals(other.IsService)
            && InitializationTimeout.ValueEquals(other.InitializationTimeout)
            && ApplicationConfig.ValueEquals(other.ApplicationConfig)
            && IframeConfig.ValueEquals(other.IframeConfig)
            && ApplicationType.ValueEquals(other.ApplicationType)
            && AuthConfig.ValueEquals(other.AuthConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ApplicationSourceConfig);
        hash.AddValue(Subscriptions);
        hash.AddValue(Publications);
        hash.AddValue(Permissions);
        hash.AddValue(IsService);
        hash.AddValue(InitializationTimeout);
        hash.AddValue(ApplicationConfig);
        hash.AddValue(IframeConfig);
        hash.AddValue(ApplicationType);
        hash.AddValue(AuthConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
