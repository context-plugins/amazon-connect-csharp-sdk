using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PhoneNumberTypeListPhoneNumbers>))]
public sealed class PhoneNumberTypeListPhoneNumbers : OpenStringEnum<PhoneNumberTypeListPhoneNumbers>
{
    private PhoneNumberTypeListPhoneNumbers(string value) : base(value)
    {
    }

    public static readonly PhoneNumberTypeListPhoneNumbers TollFree = new("TOLL_FREE");

    public static readonly PhoneNumberTypeListPhoneNumbers Did = new("DID");

    public static readonly PhoneNumberTypeListPhoneNumbers Uifn = new("UIFN");

    public static readonly PhoneNumberTypeListPhoneNumbers Shared = new("SHARED");

    public static readonly PhoneNumberTypeListPhoneNumbers ThirdPartyTf = new("THIRD_PARTY_TF");

    public static readonly PhoneNumberTypeListPhoneNumbers ThirdPartyDid = new("THIRD_PARTY_DID");

    public static readonly PhoneNumberTypeListPhoneNumbers ShortCode = new("SHORT_CODE");

    public TResult Match<TResult>(Func<TResult> onTollFree,
        Func<TResult> onDid,
        Func<TResult> onUifn,
        Func<TResult> onShared,
        Func<TResult> onThirdPartyTf,
        Func<TResult> onThirdPartyDid,
        Func<TResult> onShortCode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TollFree => onTollFree(),
            _ when this == Did => onDid(),
            _ when this == Uifn => onUifn(),
            _ when this == Shared => onShared(),
            _ when this == ThirdPartyTf => onThirdPartyTf(),
            _ when this == ThirdPartyDid => onThirdPartyDid(),
            _ when this == ShortCode => onShortCode(),
            _ => otherwise(Value)
        };

    public void Match(Action onTollFree,
        Action onDid,
        Action onUifn,
        Action onShared,
        Action onThirdPartyTf,
        Action onThirdPartyDid,
        Action onShortCode,
        Action<string> otherwise)
    {
        if (this == TollFree) onTollFree();
        else if (this == Did) onDid();
        else if (this == Uifn) onUifn();
        else if (this == Shared) onShared();
        else if (this == ThirdPartyTf) onThirdPartyTf();
        else if (this == ThirdPartyDid) onThirdPartyDid();
        else if (this == ShortCode) onShortCode();
        else otherwise(Value);
    }
}
