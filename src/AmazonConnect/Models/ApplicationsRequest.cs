using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ApplicationsRequest
{
    /// <summary>
    /// The name of the application.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The namespace of the application.
    /// </summary>
    [JsonPropertyName("Namespace")]
    public required string Namespace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonPropertyName("ApplicationSourceConfig")]
    public required ApplicationSourceConfig ApplicationSourceConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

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

    public virtual bool Equals(ApplicationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Namespace.ValueEquals(other.Namespace)
            && Description.ValueEquals(other.Description)
            && ApplicationSourceConfig.ValueEquals(other.ApplicationSourceConfig)
            && Subscriptions.ValueEquals(other.Subscriptions)
            && Publications.ValueEquals(other.Publications)
            && ClientToken.ValueEquals(other.ClientToken)
            && Tags.ValueEquals(other.Tags)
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
        hash.AddValue(Namespace);
        hash.AddValue(Description);
        hash.AddValue(ApplicationSourceConfig);
        hash.AddValue(Subscriptions);
        hash.AddValue(Publications);
        hash.AddValue(ClientToken);
        hash.AddValue(Tags);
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
