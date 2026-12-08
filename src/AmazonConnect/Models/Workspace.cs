using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record Workspace
{
    /// <summary>
    /// Controls who can access the workspace. Valid values are: ALL (all users), ASSIGNED (only assigned users and routing profiles), and NONE (not visible).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Visibility")]
    public VisibilityAmazonConnectServiceWorkspacesApi? Visibility { get; init; }

    /// <summary>
    /// The unique identifier of the workspace.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the workspace.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the workspace.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Theme")]
    public WorkspaceTheme? Theme { get; init; }

    /// <summary>
    /// The title displayed for the workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Title")]
    public string? Title { get; init; }

    /// <summary>
    /// The timestamp when the workspace was last modified.
    /// </summary>
    [JsonPropertyName("LastModifiedTime")]
    public required DateTimeOffset LastModifiedTime { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the workspace was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedRegion")]
    public string? LastModifiedRegion { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for the workspace.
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

    public virtual bool Equals(Workspace? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Visibility.ValueEquals(other.Visibility)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && Description.ValueEquals(other.Description)
            && Theme.ValueEquals(other.Theme)
            && Title.ValueEquals(other.Title)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Visibility);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(Description);
        hash.AddValue(Theme);
        hash.AddValue(Title);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedRegion);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
