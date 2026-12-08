using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Indicates how an outbound campaign call is actually disposed if the contact is connected to Connect Customer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnsweringMachineDetectionStatus>))]
public sealed class AnsweringMachineDetectionStatus : OpenStringEnum<AnsweringMachineDetectionStatus>
{
    private AnsweringMachineDetectionStatus(string value) : base(value)
    {
    }

    public static readonly AnsweringMachineDetectionStatus Answered = new("ANSWERED");

    public static readonly AnsweringMachineDetectionStatus Undetected = new("UNDETECTED");

    public static readonly AnsweringMachineDetectionStatus Error = new("ERROR");

    public static readonly AnsweringMachineDetectionStatus HumanAnswered = new("HUMAN_ANSWERED");

    public static readonly AnsweringMachineDetectionStatus SitToneDetected = new("SIT_TONE_DETECTED");

    public static readonly AnsweringMachineDetectionStatus SitToneBusy = new("SIT_TONE_BUSY");

    public static readonly AnsweringMachineDetectionStatus SitToneInvalidNumber = new("SIT_TONE_INVALID_NUMBER");

    public static readonly AnsweringMachineDetectionStatus FaxMachineDetected = new("FAX_MACHINE_DETECTED");

    public static readonly AnsweringMachineDetectionStatus VoicemailBeep = new("VOICEMAIL_BEEP");

    public static readonly AnsweringMachineDetectionStatus VoicemailNoBeep = new("VOICEMAIL_NO_BEEP");

    public static readonly AnsweringMachineDetectionStatus AmdUnresolved = new("AMD_UNRESOLVED");

    public static readonly AnsweringMachineDetectionStatus AmdUnanswered = new("AMD_UNANSWERED");

    public static readonly AnsweringMachineDetectionStatus AmdError = new("AMD_ERROR");

    public static readonly AnsweringMachineDetectionStatus AmdNotApplicable = new("AMD_NOT_APPLICABLE");

    public TResult Match<TResult>(Func<TResult> onAnswered,
        Func<TResult> onUndetected,
        Func<TResult> onError,
        Func<TResult> onHumanAnswered,
        Func<TResult> onSitToneDetected,
        Func<TResult> onSitToneBusy,
        Func<TResult> onSitToneInvalidNumber,
        Func<TResult> onFaxMachineDetected,
        Func<TResult> onVoicemailBeep,
        Func<TResult> onVoicemailNoBeep,
        Func<TResult> onAmdUnresolved,
        Func<TResult> onAmdUnanswered,
        Func<TResult> onAmdError,
        Func<TResult> onAmdNotApplicable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Answered => onAnswered(),
            _ when this == Undetected => onUndetected(),
            _ when this == Error => onError(),
            _ when this == HumanAnswered => onHumanAnswered(),
            _ when this == SitToneDetected => onSitToneDetected(),
            _ when this == SitToneBusy => onSitToneBusy(),
            _ when this == SitToneInvalidNumber => onSitToneInvalidNumber(),
            _ when this == FaxMachineDetected => onFaxMachineDetected(),
            _ when this == VoicemailBeep => onVoicemailBeep(),
            _ when this == VoicemailNoBeep => onVoicemailNoBeep(),
            _ when this == AmdUnresolved => onAmdUnresolved(),
            _ when this == AmdUnanswered => onAmdUnanswered(),
            _ when this == AmdError => onAmdError(),
            _ when this == AmdNotApplicable => onAmdNotApplicable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnswered,
        Action onUndetected,
        Action onError,
        Action onHumanAnswered,
        Action onSitToneDetected,
        Action onSitToneBusy,
        Action onSitToneInvalidNumber,
        Action onFaxMachineDetected,
        Action onVoicemailBeep,
        Action onVoicemailNoBeep,
        Action onAmdUnresolved,
        Action onAmdUnanswered,
        Action onAmdError,
        Action onAmdNotApplicable,
        Action<string> otherwise)
    {
        if (this == Answered) onAnswered();
        else if (this == Undetected) onUndetected();
        else if (this == Error) onError();
        else if (this == HumanAnswered) onHumanAnswered();
        else if (this == SitToneDetected) onSitToneDetected();
        else if (this == SitToneBusy) onSitToneBusy();
        else if (this == SitToneInvalidNumber) onSitToneInvalidNumber();
        else if (this == FaxMachineDetected) onFaxMachineDetected();
        else if (this == VoicemailBeep) onVoicemailBeep();
        else if (this == VoicemailNoBeep) onVoicemailNoBeep();
        else if (this == AmdUnresolved) onAmdUnresolved();
        else if (this == AmdUnanswered) onAmdUnanswered();
        else if (this == AmdError) onAmdError();
        else if (this == AmdNotApplicable) onAmdNotApplicable();
        else otherwise(Value);
    }
}
