using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactTaskRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    [JsonPropertyName("InstanceId")]
    public required string InstanceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the previous chat, voice, or task contact. Any updates to user-defined attributes to task contacts linked using the same PreviousContactID will affect every contact in the chain. There can be a maximum of 12 linked task contacts in a chain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousContactId")]
    public string? PreviousContactId { get; init; }

    /// <summary>
    /// The identifier of the flow for initiating the tasks. To see the ContactFlowId in the Connect Customer admin website, on the navigation menu go to Routing, Flows. Choose the flow. On the flow page, under the name of the flow, choose Show additional flow information. The ContactFlowId is the last part of the ARN, shown here in bold: arn:aws:connect:us-west-2:xxxxxxxxxxxx:instance/xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx/contact-flow/846ec553-a005-41c0-8341-xxxxxxxxxxxx
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactFlowId")]
    public string? ContactFlowId { get; init; }

    /// <summary>
    /// A custom key-value pair using an attribute map. The attributes are standard Connect Customer attributes, and can be accessed in flows just like any other contact attributes. There can be up to 32,768 UTF-8 bytes across all key-value pairs per contact. Attribute keys can include only alphanumeric, dash, and underscore characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The name of a task that is shown to an agent in the Contact Control Panel (CCP).
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A formatted URL that is shown to an agent in the Contact Control Panel (CCP). Tasks can have the following reference types at the time of creation: URL | NUMBER | STRING | DATE | EMAIL. ATTACHMENT is not a supported reference type during task creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("References")]
    public IReadOnlyDictionary<string, Reference>? References
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A description of the task that is shown to an agent in the Contact Control Panel (CCP).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The timestamp, in Unix Epoch seconds format, at which to start running the inbound flow. The scheduled time cannot be in the past. It must be within up to 6 days in future.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduledTime")]
    public DateTimeOffset? ScheduledTime { get; init; }

    /// <summary>
    /// A unique identifier for the task template. For more information about task templates, see Create task templates in the Connect Customer Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskTemplateId")]
    public string? TaskTemplateId { get; init; }

    /// <summary>
    /// The identifier for the quick connect. Tasks that are created by using QuickConnectId will use the flow that is defined on agent or queue quick connect. For more information about quick connects, see Create quick connects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuickConnectId")]
    public string? QuickConnectId { get; init; }

    /// <summary>
    /// The contactId that is related to this contact. Linking tasks together by using RelatedContactID copies over contact attributes from the related task contact to the new task contact. All updates to user-defined attributes in the new task contact are limited to the individual contact ID, unlike what happens when tasks are linked by using PreviousContactID. There are no limits to the number of contacts that can be linked by using RelatedContactId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedContactId")]
    public string? RelatedContactId { get; init; }

    /// <summary>
    /// A set of system defined key-value pairs stored on individual contact segments (unique contact ID) using an attribute map. The attributes are standard Connect Customer attributes. They can be accessed in flows. Attribute keys can include only alphanumeric, -, and _. This field can be used to set Contact Expiry as a duration in minutes and set a UserId for the User who created a task. To set contact expiry, a ValueMap must be specified containing the integer number of minutes the contact will be active for before expiring, with SegmentAttributes like { "connect:ContactExpiry": {"ValueMap" : { "E
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentAttributes")]
    public IReadOnlyDictionary<string, SegmentAttributeValue>? SegmentAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// List of S3 presigned URLs of task attachments and their file name. You can have a maximum of 5 attachments per task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attachments")]
    public IReadOnlyList<TaskAttachment>? Attachments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactTaskRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceId.ValueEquals(other.InstanceId)
            && PreviousContactId.ValueEquals(other.PreviousContactId)
            && ContactFlowId.ValueEquals(other.ContactFlowId)
            && Attributes.ValueEquals(other.Attributes)
            && Name.ValueEquals(other.Name)
            && References.ValueEquals(other.References)
            && Description.ValueEquals(other.Description)
            && ClientToken.ValueEquals(other.ClientToken)
            && ScheduledTime.ValueEquals(other.ScheduledTime)
            && TaskTemplateId.ValueEquals(other.TaskTemplateId)
            && QuickConnectId.ValueEquals(other.QuickConnectId)
            && RelatedContactId.ValueEquals(other.RelatedContactId)
            && SegmentAttributes.ValueEquals(other.SegmentAttributes)
            && Attachments.ValueEquals(other.Attachments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceId);
        hash.AddValue(PreviousContactId);
        hash.AddValue(ContactFlowId);
        hash.AddValue(Attributes);
        hash.AddValue(Name);
        hash.AddValue(References);
        hash.AddValue(Description);
        hash.AddValue(ClientToken);
        hash.AddValue(ScheduledTime);
        hash.AddValue(TaskTemplateId);
        hash.AddValue(QuickConnectId);
        hash.AddValue(RelatedContactId);
        hash.AddValue(SegmentAttributes);
        hash.AddValue(Attachments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
