using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record FlowDefinition
{
    /// <summary>
    /// A description of the flow you want to create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The specified name of the flow. Use underscores (_) or hyphens (-) only. Spaces are not allowed.
    /// </summary>
    [JsonPropertyName("FlowName")]
    public required string FlowName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name of the AWS Key Management Service (KMS) key you provide for encryption.
    /// </summary>
    [JsonPropertyName("KmsArn")]
    public required string KmsArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("SourceFlowConfig")]
    public required SourceFlowConfig SourceFlowConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of tasks that Customer Profiles performs while transferring the data in the flow run.
    /// </summary>
    [JsonPropertyName("Tasks")]
    public required IReadOnlyList<TaskModel> Tasks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("TriggerConfig")]
    public required TriggerConfig TriggerConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && FlowName.ValueEquals(other.FlowName)
            && KmsArn.ValueEquals(other.KmsArn)
            && SourceFlowConfig.ValueEquals(other.SourceFlowConfig)
            && Tasks.ValueEquals(other.Tasks)
            && TriggerConfig.ValueEquals(other.TriggerConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(FlowName);
        hash.AddValue(KmsArn);
        hash.AddValue(SourceFlowConfig);
        hash.AddValue(Tasks);
        hash.AddValue(TriggerConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
