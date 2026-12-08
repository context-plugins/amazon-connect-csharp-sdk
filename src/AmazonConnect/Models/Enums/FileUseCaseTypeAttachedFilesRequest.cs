using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The use case for the file. Only ATTACHMENTS are supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileUseCaseTypeAttachedFilesRequest>))]
public sealed class FileUseCaseTypeAttachedFilesRequest : OpenStringEnum<FileUseCaseTypeAttachedFilesRequest>
{
    private FileUseCaseTypeAttachedFilesRequest(string value) : base(value)
    {
    }

    public static readonly FileUseCaseTypeAttachedFilesRequest ContactAnalysis = new("CONTACT_ANALYSIS");

    public static readonly FileUseCaseTypeAttachedFilesRequest EmailMessage = new("EMAIL_MESSAGE");

    public static readonly FileUseCaseTypeAttachedFilesRequest EmailMessagePlainText = new("EMAIL_MESSAGE_PLAIN_TEXT");

    public static readonly FileUseCaseTypeAttachedFilesRequest EmailMessageRedacted = new("EMAIL_MESSAGE_REDACTED");

    public static readonly FileUseCaseTypeAttachedFilesRequest EmailMessagePlainTextRedacted = new(
        "EMAIL_MESSAGE_PLAIN_TEXT_REDACTED");

    public static readonly FileUseCaseTypeAttachedFilesRequest Attachment = new("ATTACHMENT");

    public static readonly FileUseCaseTypeAttachedFilesRequest VoiceRecording = new("VOICE_RECORDING");

    public TResult Match<TResult>(Func<TResult> onContactAnalysis,
        Func<TResult> onEmailMessage,
        Func<TResult> onEmailMessagePlainText,
        Func<TResult> onEmailMessageRedacted,
        Func<TResult> onEmailMessagePlainTextRedacted,
        Func<TResult> onAttachment,
        Func<TResult> onVoiceRecording,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContactAnalysis => onContactAnalysis(),
            _ when this == EmailMessage => onEmailMessage(),
            _ when this == EmailMessagePlainText => onEmailMessagePlainText(),
            _ when this == EmailMessageRedacted => onEmailMessageRedacted(),
            _ when this == EmailMessagePlainTextRedacted => onEmailMessagePlainTextRedacted(),
            _ when this == Attachment => onAttachment(),
            _ when this == VoiceRecording => onVoiceRecording(),
            _ => otherwise(Value)
        };

    public void Match(Action onContactAnalysis,
        Action onEmailMessage,
        Action onEmailMessagePlainText,
        Action onEmailMessageRedacted,
        Action onEmailMessagePlainTextRedacted,
        Action onAttachment,
        Action onVoiceRecording,
        Action<string> otherwise)
    {
        if (this == ContactAnalysis) onContactAnalysis();
        else if (this == EmailMessage) onEmailMessage();
        else if (this == EmailMessagePlainText) onEmailMessagePlainText();
        else if (this == EmailMessageRedacted) onEmailMessageRedacted();
        else if (this == EmailMessagePlainTextRedacted) onEmailMessagePlainTextRedacted();
        else if (this == Attachment) onAttachment();
        else if (this == VoiceRecording) onVoiceRecording();
        else otherwise(Value);
    }
}
