using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The language code of the vocabulary entries. For a list of languages and their corresponding language codes, see What is Amazon Transcribe?
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LanguageCode>))]
public sealed class LanguageCode : OpenStringEnum<LanguageCode>
{
    private LanguageCode(string value) : base(value)
    {
    }

    public static readonly LanguageCode ArAe = new("ar-AE");

    public static readonly LanguageCode DeCh = new("de-CH");

    public static readonly LanguageCode DeDe = new("de-DE");

    public static readonly LanguageCode EnAb = new("en-AB");

    public static readonly LanguageCode EnAu = new("en-AU");

    public static readonly LanguageCode EnGb = new("en-GB");

    public static readonly LanguageCode EnIe = new("en-IE");

    public static readonly LanguageCode EnIn = new("en-IN");

    public static readonly LanguageCode EnUs = new("en-US");

    public static readonly LanguageCode EnWl = new("en-WL");

    public static readonly LanguageCode EsEs = new("es-ES");

    public static readonly LanguageCode EsUs = new("es-US");

    public static readonly LanguageCode FrCa = new("fr-CA");

    public static readonly LanguageCode FrFr = new("fr-FR");

    public static readonly LanguageCode HiIn = new("hi-IN");

    public static readonly LanguageCode ItIt = new("it-IT");

    public static readonly LanguageCode JaJp = new("ja-JP");

    public static readonly LanguageCode KoKr = new("ko-KR");

    public static readonly LanguageCode PtBr = new("pt-BR");

    public static readonly LanguageCode PtPt = new("pt-PT");

    public static readonly LanguageCode ZhCn = new("zh-CN");

    public static readonly LanguageCode EnNz = new("en-NZ");

    public static readonly LanguageCode EnZa = new("en-ZA");

    public static readonly LanguageCode CaEs = new("ca-ES");

    public static readonly LanguageCode DaDk = new("da-DK");

    public static readonly LanguageCode FiFi = new("fi-FI");

    public static readonly LanguageCode IdId = new("id-ID");

    public static readonly LanguageCode MsMy = new("ms-MY");

    public static readonly LanguageCode NlNl = new("nl-NL");

    public static readonly LanguageCode NoNo = new("no-NO");

    public static readonly LanguageCode PlPl = new("pl-PL");

    public static readonly LanguageCode SvSe = new("sv-SE");

    public static readonly LanguageCode TlPh = new("tl-PH");

    public TResult Match<TResult>(Func<TResult> onArAe,
        Func<TResult> onDeCh,
        Func<TResult> onDeDe,
        Func<TResult> onEnAb,
        Func<TResult> onEnAu,
        Func<TResult> onEnGb,
        Func<TResult> onEnIe,
        Func<TResult> onEnIn,
        Func<TResult> onEnUs,
        Func<TResult> onEnWl,
        Func<TResult> onEsEs,
        Func<TResult> onEsUs,
        Func<TResult> onFrCa,
        Func<TResult> onFrFr,
        Func<TResult> onHiIn,
        Func<TResult> onItIt,
        Func<TResult> onJaJp,
        Func<TResult> onKoKr,
        Func<TResult> onPtBr,
        Func<TResult> onPtPt,
        Func<TResult> onZhCn,
        Func<TResult> onEnNz,
        Func<TResult> onEnZa,
        Func<TResult> onCaEs,
        Func<TResult> onDaDk,
        Func<TResult> onFiFi,
        Func<TResult> onIdId,
        Func<TResult> onMsMy,
        Func<TResult> onNlNl,
        Func<TResult> onNoNo,
        Func<TResult> onPlPl,
        Func<TResult> onSvSe,
        Func<TResult> onTlPh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ArAe => onArAe(),
            _ when this == DeCh => onDeCh(),
            _ when this == DeDe => onDeDe(),
            _ when this == EnAb => onEnAb(),
            _ when this == EnAu => onEnAu(),
            _ when this == EnGb => onEnGb(),
            _ when this == EnIe => onEnIe(),
            _ when this == EnIn => onEnIn(),
            _ when this == EnUs => onEnUs(),
            _ when this == EnWl => onEnWl(),
            _ when this == EsEs => onEsEs(),
            _ when this == EsUs => onEsUs(),
            _ when this == FrCa => onFrCa(),
            _ when this == FrFr => onFrFr(),
            _ when this == HiIn => onHiIn(),
            _ when this == ItIt => onItIt(),
            _ when this == JaJp => onJaJp(),
            _ when this == KoKr => onKoKr(),
            _ when this == PtBr => onPtBr(),
            _ when this == PtPt => onPtPt(),
            _ when this == ZhCn => onZhCn(),
            _ when this == EnNz => onEnNz(),
            _ when this == EnZa => onEnZa(),
            _ when this == CaEs => onCaEs(),
            _ when this == DaDk => onDaDk(),
            _ when this == FiFi => onFiFi(),
            _ when this == IdId => onIdId(),
            _ when this == MsMy => onMsMy(),
            _ when this == NlNl => onNlNl(),
            _ when this == NoNo => onNoNo(),
            _ when this == PlPl => onPlPl(),
            _ when this == SvSe => onSvSe(),
            _ when this == TlPh => onTlPh(),
            _ => otherwise(Value)
        };

    public void Match(Action onArAe,
        Action onDeCh,
        Action onDeDe,
        Action onEnAb,
        Action onEnAu,
        Action onEnGb,
        Action onEnIe,
        Action onEnIn,
        Action onEnUs,
        Action onEnWl,
        Action onEsEs,
        Action onEsUs,
        Action onFrCa,
        Action onFrFr,
        Action onHiIn,
        Action onItIt,
        Action onJaJp,
        Action onKoKr,
        Action onPtBr,
        Action onPtPt,
        Action onZhCn,
        Action onEnNz,
        Action onEnZa,
        Action onCaEs,
        Action onDaDk,
        Action onFiFi,
        Action onIdId,
        Action onMsMy,
        Action onNlNl,
        Action onNoNo,
        Action onPlPl,
        Action onSvSe,
        Action onTlPh,
        Action<string> otherwise)
    {
        if (this == ArAe) onArAe();
        else if (this == DeCh) onDeCh();
        else if (this == DeDe) onDeDe();
        else if (this == EnAb) onEnAb();
        else if (this == EnAu) onEnAu();
        else if (this == EnGb) onEnGb();
        else if (this == EnIe) onEnIe();
        else if (this == EnIn) onEnIn();
        else if (this == EnUs) onEnUs();
        else if (this == EnWl) onEnWl();
        else if (this == EsEs) onEsEs();
        else if (this == EsUs) onEsUs();
        else if (this == FrCa) onFrCa();
        else if (this == FrFr) onFrFr();
        else if (this == HiIn) onHiIn();
        else if (this == ItIt) onItIt();
        else if (this == JaJp) onJaJp();
        else if (this == KoKr) onKoKr();
        else if (this == PtBr) onPtBr();
        else if (this == PtPt) onPtPt();
        else if (this == ZhCn) onZhCn();
        else if (this == EnNz) onEnNz();
        else if (this == EnZa) onEnZa();
        else if (this == CaEs) onCaEs();
        else if (this == DaDk) onDaDk();
        else if (this == FiFi) onFiFi();
        else if (this == IdId) onIdId();
        else if (this == MsMy) onMsMy();
        else if (this == NlNl) onNlNl();
        else if (this == NoNo) onNoNo();
        else if (this == PlPl) onPlPl();
        else if (this == SvSe) onSvSe();
        else if (this == TlPh) onTlPh();
        else otherwise(Value);
    }
}
