using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetTaskTemplateResponse
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// A unique identifier for the task template.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN).
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the task template.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the task template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The identifier of the flow that runs by default when a task is created by referencing this template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactFlowId")]
    public string? ContactFlowId { get; init; }

    /// <summary>
    /// The ContactFlowId for the flow that will be run if this template is used to create a self-assigned task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelfAssignFlowId")]
    public string? SelfAssignFlowId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactHooks")]
    public TaskTemplateContactHooks? ContactHooks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Constraints")]
    public TaskTemplateConstraints? Constraints { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Defaults")]
    public TaskTemplateDefaults? Defaults { get; init; }

    /// <summary>
    /// Fields that are part of the template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fields")]
    public IReadOnlyList<TaskTemplateField>? Fields { get; init; }

    /// <summary>
    /// Marks a template as ACTIVE or INACTIVE for a task to refer to it. Tasks can only be created from ACTIVE templates. If a template is marked as INACTIVE, then a task that refers to this template cannot be created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonConnectServiceTaskApi? Status { get; init; }

    /// <summary>
    /// The timestamp when the task template was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// The timestamp when the task template was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTime")]
    public DateTimeOffset? CreatedTime { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource. For example, { "Tags": {"key1":"value1", "key2":"value2"} }.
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

    public virtual bool Equals(GetTaskTemplateResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceId.ValueEquals(other.InstanceId)
            && Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ContactFlowId.ValueEquals(other.ContactFlowId)
            && SelfAssignFlowId.ValueEquals(other.SelfAssignFlowId)
            && ContactHooks.ValueEquals(other.ContactHooks)
            && Constraints.ValueEquals(other.Constraints)
            && Defaults.ValueEquals(other.Defaults)
            && Fields.ValueEquals(other.Fields)
            && Status.ValueEquals(other.Status)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceId);
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ContactFlowId);
        hash.AddValue(SelfAssignFlowId);
        hash.AddValue(ContactHooks);
        hash.AddValue(Constraints);
        hash.AddValue(Defaults);
        hash.AddValue(Fields);
        hash.AddValue(Status);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(CreatedTime);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
