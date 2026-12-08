using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AttachmentScopeVariantRcslei>))]
public sealed class AttachmentScopeVariantRcslei : OpenStringEnum<AttachmentScopeVariantRcslei>
{
    private AttachmentScopeVariantRcslei(string value) : base(value)
    {
    }

    public static readonly AttachmentScopeVariantRcslei Email = new("EMAIL");

    public static readonly AttachmentScopeVariantRcslei Chat = new("CHAT");

    public static readonly AttachmentScopeVariantRcslei Case = new("CASE");

    public static readonly AttachmentScopeVariantRcslei Task = new("TASK");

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
