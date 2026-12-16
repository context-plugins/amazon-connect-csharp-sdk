using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateDomainLayoutResponse
{
    /// <summary>
    /// The unique name of the layout.
    /// </summary>
    [JsonPropertyName("LayoutDefinitionName")]
    public required string LayoutDefinitionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the layout
    /// </summary>
    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display name of the layout
    /// </summary>
    [JsonPropertyName("DisplayName")]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If set to true for a layout, this layout will be used by default to view data. If set to false, then the layout will not be used by default, but it can be used to view data by explicitly selecting it in the console.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsDefault")]
    public bool? IsDefault { get; init; }

    /// <summary>
    /// The type of layout that can be used to view data under customer profiles domain.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("LayoutType")]
    public string LayoutType { get; private init; } = "PROFILE_EXPLORER";

    /// <summary>
    /// A customizable layout that can be used to view data under Customer Profiles domain.
    /// </summary>
    [JsonPropertyName("Layout")]
    public required string Layout
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version used to create layout.
    /// </summary>
    [JsonPropertyName("Version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The timestamp of when the layout was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the layout was most recently updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDomainLayoutResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LayoutDefinitionName.ValueEquals(other.LayoutDefinitionName)
            && Description.ValueEquals(other.Description)
            && DisplayName.ValueEquals(other.DisplayName)
            && IsDefault.ValueEquals(other.IsDefault)
            && LayoutType.ValueEquals(other.LayoutType)
            && Layout.ValueEquals(other.Layout)
            && Version.ValueEquals(other.Version)
            && Tags.ValueEquals(other.Tags)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LayoutDefinitionName);
        hash.AddValue(Description);
        hash.AddValue(DisplayName);
        hash.AddValue(IsDefault);
        hash.AddValue(LayoutType);
        hash.AddValue(Layout);
        hash.AddValue(Version);
        hash.AddValue(Tags);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
