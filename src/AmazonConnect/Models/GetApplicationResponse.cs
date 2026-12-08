using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetApplicationResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// A unique identifier for the Application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The namespace of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Namespace")]
    public string? Namespace { get; init; }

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
    /// The created time of the Application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTime")]
    public DateTimeOffset? CreatedTime { get; init; }

    /// <summary>
    /// The last modified time of the Application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the application was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedRegion")]
    public string? LastModifiedRegion { get; init; }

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

    public virtual bool Equals(GetApplicationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Namespace.ValueEquals(other.Namespace)
            && Description.ValueEquals(other.Description)
            && ApplicationSourceConfig.ValueEquals(other.ApplicationSourceConfig)
            && Subscriptions.ValueEquals(other.Subscriptions)
            && Publications.ValueEquals(other.Publications)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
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
        hash.AddValue(Arn);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Namespace);
        hash.AddValue(Description);
        hash.AddValue(ApplicationSourceConfig);
        hash.AddValue(Subscriptions);
        hash.AddValue(Publications);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedRegion);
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
