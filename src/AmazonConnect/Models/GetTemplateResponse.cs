using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetTemplateResponse
{
    /// <summary>
    /// A unique identifier of a template.
    /// </summary>
    [JsonPropertyName("templateId")]
    public required string TemplateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the template.
    /// </summary>
    [JsonPropertyName("templateArn")]
    public required string TemplateArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the template.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A brief description of the template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("layoutConfiguration")]
    public LayoutConfiguration? LayoutConfiguration { get; init; }

    /// <summary>
    /// A list of fields that must contain a value for a case to be successfully created with this template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredFields")]
    public IReadOnlyList<RequiredField>? RequiredFields { get; init; }

    /// <summary>
    /// A map of key-value pairs that represent tags on a resource. Tags are used to organize, track, or control access for this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The status of the template.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Denotes whether or not the resource has been deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleted")]
    public bool? Deleted { get; init; }

    /// <summary>
    /// Timestamp at which the resource was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdTime")]
    public DateTimeOffset? CreatedTime { get; init; }

    /// <summary>
    /// Timestamp at which the resource was created or last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// A list of case rules (also known as case field conditions) on a template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rules")]
    public IReadOnlyList<TemplateRule>? Rules { get; init; }

    /// <summary>
    /// Defines tag propagation configuration for resources created within a domain. Tags specified here will be automatically applied to resources being created for the specified resource type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tagPropagationConfigurations")]
    public IReadOnlyList<TagPropagationConfiguration>? TagPropagationConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetTemplateResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TemplateId.ValueEquals(other.TemplateId)
            && TemplateArn.ValueEquals(other.TemplateArn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && LayoutConfiguration.ValueEquals(other.LayoutConfiguration)
            && RequiredFields.ValueEquals(other.RequiredFields)
            && Tags.ValueEquals(other.Tags)
            && Status.ValueEquals(other.Status)
            && Deleted.ValueEquals(other.Deleted)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && Rules.ValueEquals(other.Rules)
            && TagPropagationConfigurations.ValueEquals(other.TagPropagationConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TemplateId);
        hash.AddValue(TemplateArn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(LayoutConfiguration);
        hash.AddValue(RequiredFields);
        hash.AddValue(Tags);
        hash.AddValue(Status);
        hash.AddValue(Deleted);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(Rules);
        hash.AddValue(TagPropagationConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
