using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The scope of the attachment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttachmentScopeUpdateAttachedFilesConfigurationResponse>))]
public sealed class AttachmentScopeUpdateAttachedFilesConfigurationResponse : OpenStringEnum<AttachmentScopeUpdateAttachedFilesConfigurationResponse>
{
    private AttachmentScopeUpdateAttachedFilesConfigurationResponse(string value) : base(value)
    {
    }

    public static readonly AttachmentScopeUpdateAttachedFilesConfigurationResponse Email = new("EMAIL");

    public static readonly AttachmentScopeUpdateAttachedFilesConfigurationResponse Chat = new("CHAT");

    public static readonly AttachmentScopeUpdateAttachedFilesConfigurationResponse Case = new("CASE");

    public static readonly AttachmentScopeUpdateAttachedFilesConfigurationResponse Task = new("TASK");

    public TResult Match<TResult>(Func<TResult> onEmail,
        Func<TResult> onChat,
        Func<TResult> onCase,
        Func<TResult> onTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Email => onEmail(),
            _ when this == Chat => onChat(),
            _ when this == Case => onCase(),
            _ when this == Task => onTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmail, Action onChat, Action onCase, Action onTask, Action<string> otherwise)
    {
        if (this == Email) onEmail();
        else if (this == Chat) onChat();
        else if (this == Case) onCase();
        else if (this == Task) onTask();
        else otherwise(Value);
    }
}
