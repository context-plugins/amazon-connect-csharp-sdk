using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record TemplateSummary
{
    /// <summary>
    /// The unique identifier for the template.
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
    /// The template name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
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
    /// Defines tag propagation configuration for resources created within a domain. Tags specified here will be automatically applied to resources being created for the specified resource type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tagPropagationConfigurations")]
    public IReadOnlyList<TagPropagationConfiguration>? TagPropagationConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TemplateSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TemplateId.ValueEquals(other.TemplateId)
            && TemplateArn.ValueEquals(other.TemplateArn)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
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
        hash.AddValue(Status);
        hash.AddValue(TagPropagationConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
