using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The language of the evaluation form.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EvaluationFormLanguage>))]
public sealed class EvaluationFormLanguage : OpenStringEnum<EvaluationFormLanguage>
{
    private EvaluationFormLanguage(string value) : base(value)
    {
    }

    public static readonly EvaluationFormLanguage DeDe = new("de-DE");

    public static readonly EvaluationFormLanguage EnUs = new("en-US");

    public static readonly EvaluationFormLanguage EsEs = new("es-ES");

    public static readonly EvaluationFormLanguage FrFr = new("fr-FR");

    public static readonly EvaluationFormLanguage ItIt = new("it-IT");

    public static readonly EvaluationFormLanguage PtBr = new("pt-BR");

    public static readonly EvaluationFormLanguage JaJp = new("ja-JP");

    public static readonly EvaluationFormLanguage KoKr = new("ko-KR");

    public static readonly EvaluationFormLanguage ZhCn = new("zh-CN");

    public static readonly EvaluationFormLanguage MsMy = new("ms-MY");

    public static readonly EvaluationFormLanguage AfZa = new("af-ZA");

    public static readonly EvaluationFormLanguage SqAl = new("sq-AL");

    public static readonly EvaluationFormLanguage AmEt = new("am-ET");

    public static readonly EvaluationFormLanguage ArAe = new("ar-AE");

    public static readonly EvaluationFormLanguage ArSa = new("ar-SA");

    public static readonly EvaluationFormLanguage HyAm = new("hy-AM");

    public static readonly EvaluationFormLanguage EuEs = new("eu-ES");

    public static readonly EvaluationFormLanguage BeBy = new("be-BY");

    public static readonly EvaluationFormLanguage BsBa = new("bs-BA");

    public static readonly EvaluationFormLanguage BgBg = new("bg-BG");

    public static readonly EvaluationFormLanguage CaEs = new("ca-ES");

    public static readonly EvaluationFormLanguage CkbIr = new("ckb-IR");

    public static readonly EvaluationFormLanguage CkbIq = new("ckb-IQ");

    public static readonly EvaluationFormLanguage ZhTw = new("zh-TW");

    public static readonly EvaluationFormLanguage HrHr = new("hr-HR");

    public static readonly EvaluationFormLanguage CsCz = new("cs-CZ");

    public static readonly EvaluationFormLanguage DaDk = new("da-DK");

    public static readonly EvaluationFormLanguage NlBe = new("nl-BE");

    public static readonly EvaluationFormLanguage NlNl = new("nl-NL");

    public static readonly EvaluationFormLanguage EnAu = new("en-AU");

    public static readonly EvaluationFormLanguage EnIn = new("en-IN");

    public static readonly EvaluationFormLanguage EnIe = new("en-IE");

    public static readonly EvaluationFormLanguage EnNz = new("en-NZ");

    public static readonly EvaluationFormLanguage EnAb = new("en-AB");

    public static readonly EvaluationFormLanguage EnSg = new("en-SG");

    public static readonly EvaluationFormLanguage EnZa = new("en-ZA");

    public static readonly EvaluationFormLanguage EnGb = new("en-GB");

    public static readonly EvaluationFormLanguage EnWl = new("en-WL");

    public static readonly EvaluationFormLanguage FaIr = new("fa-IR");

    public static readonly EvaluationFormLanguage FaAf = new("fa-AF");

    public static readonly EvaluationFormLanguage FiFi = new("fi-FI");

    public static readonly EvaluationFormLanguage FrBe = new("fr-BE");

    public static readonly EvaluationFormLanguage FrCa = new("fr-CA");

    public static readonly EvaluationFormLanguage GaIe = new("ga-IE");

    public static readonly EvaluationFormLanguage GlEs = new("gl-ES");

    public static readonly EvaluationFormLanguage KaGe = new("ka-GE");

    public static readonly EvaluationFormLanguage DeAt = new("de-AT");

    public static readonly EvaluationFormLanguage DeCh = new("de-CH");

    public static readonly EvaluationFormLanguage ElGr = new("el-GR");

    public static readonly EvaluationFormLanguage GuIn = new("gu-IN");

    public static readonly EvaluationFormLanguage HtHt = new("ht-HT");

    public static readonly EvaluationFormLanguage HeIl = new("he-IL");

    public static readonly EvaluationFormLanguage HiIn = new("hi-IN");

    public static readonly EvaluationFormLanguage HuHu = new("hu-HU");

    public static readonly EvaluationFormLanguage IsIs = new("is-IS");

    public static readonly EvaluationFormLanguage IdId = new("id-ID");

    public static readonly EvaluationFormLanguage JvId = new("jv-ID");

    public static readonly EvaluationFormLanguage KmKh = new("km-KH");

    public static readonly EvaluationFormLanguage KnIn = new("kn-IN");

    public static readonly EvaluationFormLanguage KkKz = new("kk-KZ");

    public static readonly EvaluationFormLanguage LoLa = new("lo-LA");

    public static readonly EvaluationFormLanguage LvLv = new("lv-LV");

    public static readonly EvaluationFormLanguage LtLt = new("lt-LT");

    public static readonly EvaluationFormLanguage MkMk = new("mk-MK");

    public static readonly EvaluationFormLanguage MlIn = new("ml-IN");

    public static readonly EvaluationFormLanguage MrIn = new("mr-IN");

    public static readonly EvaluationFormLanguage NeNp = new("ne-NP");

    public static readonly EvaluationFormLanguage NoNo = new("no-NO");

    public static readonly EvaluationFormLanguage OrIn = new("or-IN");

    public static readonly EvaluationFormLanguage PsAf = new("ps-AF");

    public static readonly EvaluationFormLanguage PlPl = new("pl-PL");

    public static readonly EvaluationFormLanguage PtPt = new("pt-PT");

    public static readonly EvaluationFormLanguage PaIn = new("pa-IN");

    public static readonly EvaluationFormLanguage RoRo = new("ro-RO");

    public static readonly EvaluationFormLanguage RuRu = new("ru-RU");

    public static readonly EvaluationFormLanguage SrRs = new("sr-RS");

    public static readonly EvaluationFormLanguage SiLk = new("si-LK");

    public static readonly EvaluationFormLanguage SkSk = new("sk-SK");

    public static readonly EvaluationFormLanguage SlSi = new("sl-SI");

    public static readonly EvaluationFormLanguage EsMx = new("es-MX");

    public static readonly EvaluationFormLanguage EsUs = new("es-US");

    public static readonly EvaluationFormLanguage SuId = new("su-ID");

    public static readonly EvaluationFormLanguage SwBi = new("sw-BI");

    public static readonly EvaluationFormLanguage SwKe = new("sw-KE");

    public static readonly EvaluationFormLanguage SwRw = new("sw-RW");

    public static readonly EvaluationFormLanguage SwTz = new("sw-TZ");

    public static readonly EvaluationFormLanguage SwUg = new("sw-UG");

    public static readonly EvaluationFormLanguage SvSe = new("sv-SE");

    public static readonly EvaluationFormLanguage TlPh = new("tl-PH");

    public static readonly EvaluationFormLanguage TaIn = new("ta-IN");

    public static readonly EvaluationFormLanguage TeIn = new("te-IN");

    public static readonly EvaluationFormLanguage ThTh = new("th-TH");

    public static readonly EvaluationFormLanguage TrTr = new("tr-TR");

    public static readonly EvaluationFormLanguage UkUa = new("uk-UA");

    public static readonly EvaluationFormLanguage UzUz = new("uz-UZ");

    public static readonly EvaluationFormLanguage ViVn = new("vi-VN");

    public static readonly EvaluationFormLanguage ZuZa = new("zu-ZA");

    public static readonly EvaluationFormLanguage MyMm = new("my-MM");

    public static readonly EvaluationFormLanguage SoSo = new("so-SO");

    public static readonly EvaluationFormLanguage YueHk = new("yue-HK");

    public static readonly EvaluationFormLanguage EtEe = new("et-EE");

    public static readonly EvaluationFormLanguage Hmn = new("hmn");

    public static readonly EvaluationFormLanguage LgUg = new("lg-UG");

    public static readonly EvaluationFormLanguage CyGb = new("cy-GB");

    public static readonly EvaluationFormLanguage XhZa = new("xh-ZA");

    public static readonly EvaluationFormLanguage BnBd = new("bn-BD");

    public TResult Match<TResult>(Func<TResult> onDeDe,
        Func<TResult> onEnUs,
        Func<TResult> onEsEs,
        Func<TResult> onFrFr,
        Func<TResult> onItIt,
        Func<TResult> onPtBr,
        Func<TResult> onJaJp,
        Func<TResult> onKoKr,
        Func<TResult> onZhCn,
        Func<TResult> onMsMy,
        Func<TResult> onAfZa,
        Func<TResult> onSqAl,
        Func<TResult> onAmEt,
        Func<TResult> onArAe,
        Func<TResult> onArSa,
        Func<TResult> onHyAm,
        Func<TResult> onEuEs,
        Func<TResult> onBeBy,
        Func<TResult> onBsBa,
        Func<TResult> onBgBg,
        Func<TResult> onCaEs,
        Func<TResult> onCkbIr,
        Func<TResult> onCkbIq,
        Func<TResult> onZhTw,
        Func<TResult> onHrHr,
        Func<TResult> onCsCz,
        Func<TResult> onDaDk,
        Func<TResult> onNlBe,
        Func<TResult> onNlNl,
        Func<TResult> onEnAu,
        Func<TResult> onEnIn,
        Func<TResult> onEnIe,
        Func<TResult> onEnNz,
        Func<TResult> onEnAb,
        Func<TResult> onEnSg,
        Func<TResult> onEnZa,
        Func<TResult> onEnGb,
        Func<TResult> onEnWl,
        Func<TResult> onFaIr,
        Func<TResult> onFaAf,
        Func<TResult> onFiFi,
        Func<TResult> onFrBe,
        Func<TResult> onFrCa,
        Func<TResult> onGaIe,
        Func<TResult> onGlEs,
        Func<TResult> onKaGe,
        Func<TResult> onDeAt,
        Func<TResult> onDeCh,
        Func<TResult> onElGr,
        Func<TResult> onGuIn,
        Func<TResult> onHtHt,
        Func<TResult> onHeIl,
        Func<TResult> onHiIn,
        Func<TResult> onHuHu,
        Func<TResult> onIsIs,
        Func<TResult> onIdId,
        Func<TResult> onJvId,
        Func<TResult> onKmKh,
        Func<TResult> onKnIn,
        Func<TResult> onKkKz,
        Func<TResult> onLoLa,
        Func<TResult> onLvLv,
        Func<TResult> onLtLt,
        Func<TResult> onMkMk,
        Func<TResult> onMlIn,
        Func<TResult> onMrIn,
        Func<TResult> onNeNp,
        Func<TResult> onNoNo,
        Func<TResult> onOrIn,
        Func<TResult> onPsAf,
        Func<TResult> onPlPl,
        Func<TResult> onPtPt,
        Func<TResult> onPaIn,
        Func<TResult> onRoRo,
        Func<TResult> onRuRu,
        Func<TResult> onSrRs,
        Func<TResult> onSiLk,
        Func<TResult> onSkSk,
        Func<TResult> onSlSi,
        Func<TResult> onEsMx,
        Func<TResult> onEsUs,
        Func<TResult> onSuId,
        Func<TResult> onSwBi,
        Func<TResult> onSwKe,
        Func<TResult> onSwRw,
        Func<TResult> onSwTz,
        Func<TResult> onSwUg,
        Func<TResult> onSvSe,
        Func<TResult> onTlPh,
        Func<TResult> onTaIn,
        Func<TResult> onTeIn,
        Func<TResult> onThTh,
        Func<TResult> onTrTr,
        Func<TResult> onUkUa,
        Func<TResult> onUzUz,
        Func<TResult> onViVn,
        Func<TResult> onZuZa,
        Func<TResult> onMyMm,
        Func<TResult> onSoSo,
        Func<TResult> onYueHk,
        Func<TResult> onEtEe,
        Func<TResult> onHmn,
        Func<TResult> onLgUg,
        Func<TResult> onCyGb,
        Func<TResult> onXhZa,
        Func<TResult> onBnBd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DeDe => onDeDe(),
            _ when this == EnUs => onEnUs(),
            _ when this == EsEs => onEsEs(),
            _ when this == FrFr => onFrFr(),
            _ when this == ItIt => onItIt(),
            _ when this == PtBr => onPtBr(),
            _ when this == JaJp => onJaJp(),
            _ when this == KoKr => onKoKr(),
            _ when this == ZhCn => onZhCn(),
            _ when this == MsMy => onMsMy(),
            _ when this == AfZa => onAfZa(),
            _ when this == SqAl => onSqAl(),
            _ when this == AmEt => onAmEt(),
            _ when this == ArAe => onArAe(),
            _ when this == ArSa => onArSa(),
            _ when this == HyAm => onHyAm(),
            _ when this == EuEs => onEuEs(),
            _ when this == BeBy => onBeBy(),
            _ when this == BsBa => onBsBa(),
            _ when this == BgBg => onBgBg(),
            _ when this == CaEs => onCaEs(),
            _ when this == CkbIr => onCkbIr(),
            _ when this == CkbIq => onCkbIq(),
            _ when this == ZhTw => onZhTw(),
            _ when this == HrHr => onHrHr(),
            _ when this == CsCz => onCsCz(),
            _ when this == DaDk => onDaDk(),
            _ when this == NlBe => onNlBe(),
            _ when this == NlNl => onNlNl(),
            _ when this == EnAu => onEnAu(),
            _ when this == EnIn => onEnIn(),
            _ when this == EnIe => onEnIe(),
            _ when this == EnNz => onEnNz(),
            _ when this == EnAb => onEnAb(),
            _ when this == EnSg => onEnSg(),
            _ when this == EnZa => onEnZa(),
            _ when this == EnGb => onEnGb(),
            _ when this == EnWl => onEnWl(),
            _ when this == FaIr => onFaIr(),
            _ when this == FaAf => onFaAf(),
            _ when this == FiFi => onFiFi(),
            _ when this == FrBe => onFrBe(),
            _ when this == FrCa => onFrCa(),
            _ when this == GaIe => onGaIe(),
            _ when this == GlEs => onGlEs(),
            _ when this == KaGe => onKaGe(),
            _ when this == DeAt => onDeAt(),
            _ when this == DeCh => onDeCh(),
            _ when this == ElGr => onElGr(),
            _ when this == GuIn => onGuIn(),
            _ when this == HtHt => onHtHt(),
            _ when this == HeIl => onHeIl(),
            _ when this == HiIn => onHiIn(),
            _ when this == HuHu => onHuHu(),
            _ when this == IsIs => onIsIs(),
            _ when this == IdId => onIdId(),
            _ when this == JvId => onJvId(),
            _ when this == KmKh => onKmKh(),
            _ when this == KnIn => onKnIn(),
            _ when this == KkKz => onKkKz(),
            _ when this == LoLa => onLoLa(),
            _ when this == LvLv => onLvLv(),
            _ when this == LtLt => onLtLt(),
            _ when this == MkMk => onMkMk(),
            _ when this == MlIn => onMlIn(),
            _ when this == MrIn => onMrIn(),
            _ when this == NeNp => onNeNp(),
            _ when this == NoNo => onNoNo(),
            _ when this == OrIn => onOrIn(),
            _ when this == PsAf => onPsAf(),
            _ when this == PlPl => onPlPl(),
            _ when this == PtPt => onPtPt(),
            _ when this == PaIn => onPaIn(),
            _ when this == RoRo => onRoRo(),
            _ when this == RuRu => onRuRu(),
            _ when this == SrRs => onSrRs(),
            _ when this == SiLk => onSiLk(),
            _ when this == SkSk => onSkSk(),
            _ when this == SlSi => onSlSi(),
            _ when this == EsMx => onEsMx(),
            _ when this == EsUs => onEsUs(),
            _ when this == SuId => onSuId(),
            _ when this == SwBi => onSwBi(),
            _ when this == SwKe => onSwKe(),
            _ when this == SwRw => onSwRw(),
            _ when this == SwTz => onSwTz(),
            _ when this == SwUg => onSwUg(),
            _ when this == SvSe => onSvSe(),
            _ when this == TlPh => onTlPh(),
            _ when this == TaIn => onTaIn(),
            _ when this == TeIn => onTeIn(),
            _ when this == ThTh => onThTh(),
            _ when this == TrTr => onTrTr(),
            _ when this == UkUa => onUkUa(),
            _ when this == UzUz => onUzUz(),
            _ when this == ViVn => onViVn(),
            _ when this == ZuZa => onZuZa(),
            _ when this == MyMm => onMyMm(),
            _ when this == SoSo => onSoSo(),
            _ when this == YueHk => onYueHk(),
            _ when this == EtEe => onEtEe(),
            _ when this == Hmn => onHmn(),
            _ when this == LgUg => onLgUg(),
            _ when this == CyGb => onCyGb(),
            _ when this == XhZa => onXhZa(),
            _ when this == BnBd => onBnBd(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeDe,
        Action onEnUs,
        Action onEsEs,
        Action onFrFr,
        Action onItIt,
        Action onPtBr,
        Action onJaJp,
        Action onKoKr,
        Action onZhCn,
        Action onMsMy,
        Action onAfZa,
        Action onSqAl,
        Action onAmEt,
        Action onArAe,
        Action onArSa,
        Action onHyAm,
        Action onEuEs,
        Action onBeBy,
        Action onBsBa,
        Action onBgBg,
        Action onCaEs,
        Action onCkbIr,
        Action onCkbIq,
        Action onZhTw,
        Action onHrHr,
        Action onCsCz,
        Action onDaDk,
        Action onNlBe,
        Action onNlNl,
        Action onEnAu,
        Action onEnIn,
        Action onEnIe,
        Action onEnNz,
        Action onEnAb,
        Action onEnSg,
        Action onEnZa,
        Action onEnGb,
        Action onEnWl,
        Action onFaIr,
        Action onFaAf,
        Action onFiFi,
        Action onFrBe,
        Action onFrCa,
        Action onGaIe,
        Action onGlEs,
        Action onKaGe,
        Action onDeAt,
        Action onDeCh,
        Action onElGr,
        Action onGuIn,
        Action onHtHt,
        Action onHeIl,
        Action onHiIn,
        Action onHuHu,
        Action onIsIs,
        Action onIdId,
        Action onJvId,
        Action onKmKh,
        Action onKnIn,
        Action onKkKz,
        Action onLoLa,
        Action onLvLv,
        Action onLtLt,
        Action onMkMk,
        Action onMlIn,
        Action onMrIn,
        Action onNeNp,
        Action onNoNo,
        Action onOrIn,
        Action onPsAf,
        Action onPlPl,
        Action onPtPt,
        Action onPaIn,
        Action onRoRo,
        Action onRuRu,
        Action onSrRs,
        Action onSiLk,
        Action onSkSk,
        Action onSlSi,
        Action onEsMx,
        Action onEsUs,
        Action onSuId,
        Action onSwBi,
        Action onSwKe,
        Action onSwRw,
        Action onSwTz,
        Action onSwUg,
        Action onSvSe,
        Action onTlPh,
        Action onTaIn,
        Action onTeIn,
        Action onThTh,
        Action onTrTr,
        Action onUkUa,
        Action onUzUz,
        Action onViVn,
        Action onZuZa,
        Action onMyMm,
        Action onSoSo,
        Action onYueHk,
        Action onEtEe,
        Action onHmn,
        Action onLgUg,
        Action onCyGb,
        Action onXhZa,
        Action onBnBd,
        Action<string> otherwise)
    {
        if (this == DeDe) onDeDe();
        else if (this == EnUs) onEnUs();
        else if (this == EsEs) onEsEs();
        else if (this == FrFr) onFrFr();
        else if (this == ItIt) onItIt();
        else if (this == PtBr) onPtBr();
        else if (this == JaJp) onJaJp();
        else if (this == KoKr) onKoKr();
        else if (this == ZhCn) onZhCn();
        else if (this == MsMy) onMsMy();
        else if (this == AfZa) onAfZa();
        else if (this == SqAl) onSqAl();
        else if (this == AmEt) onAmEt();
        else if (this == ArAe) onArAe();
        else if (this == ArSa) onArSa();
        else if (this == HyAm) onHyAm();
        else if (this == EuEs) onEuEs();
        else if (this == BeBy) onBeBy();
        else if (this == BsBa) onBsBa();
        else if (this == BgBg) onBgBg();
        else if (this == CaEs) onCaEs();
        else if (this == CkbIr) onCkbIr();
        else if (this == CkbIq) onCkbIq();
        else if (this == ZhTw) onZhTw();
        else if (this == HrHr) onHrHr();
        else if (this == CsCz) onCsCz();
        else if (this == DaDk) onDaDk();
        else if (this == NlBe) onNlBe();
        else if (this == NlNl) onNlNl();
        else if (this == EnAu) onEnAu();
        else if (this == EnIn) onEnIn();
        else if (this == EnIe) onEnIe();
        else if (this == EnNz) onEnNz();
        else if (this == EnAb) onEnAb();
        else if (this == EnSg) onEnSg();
        else if (this == EnZa) onEnZa();
        else if (this == EnGb) onEnGb();
        else if (this == EnWl) onEnWl();
        else if (this == FaIr) onFaIr();
        else if (this == FaAf) onFaAf();
        else if (this == FiFi) onFiFi();
        else if (this == FrBe) onFrBe();
        else if (this == FrCa) onFrCa();
        else if (this == GaIe) onGaIe();
        else if (this == GlEs) onGlEs();
        else if (this == KaGe) onKaGe();
        else if (this == DeAt) onDeAt();
        else if (this == DeCh) onDeCh();
        else if (this == ElGr) onElGr();
        else if (this == GuIn) onGuIn();
        else if (this == HtHt) onHtHt();
        else if (this == HeIl) onHeIl();
        else if (this == HiIn) onHiIn();
        else if (this == HuHu) onHuHu();
        else if (this == IsIs) onIsIs();
        else if (this == IdId) onIdId();
        else if (this == JvId) onJvId();
        else if (this == KmKh) onKmKh();
        else if (this == KnIn) onKnIn();
        else if (this == KkKz) onKkKz();
        else if (this == LoLa) onLoLa();
        else if (this == LvLv) onLvLv();
        else if (this == LtLt) onLtLt();
        else if (this == MkMk) onMkMk();
        else if (this == MlIn) onMlIn();
        else if (this == MrIn) onMrIn();
        else if (this == NeNp) onNeNp();
        else if (this == NoNo) onNoNo();
        else if (this == OrIn) onOrIn();
        else if (this == PsAf) onPsAf();
        else if (this == PlPl) onPlPl();
        else if (this == PtPt) onPtPt();
        else if (this == PaIn) onPaIn();
        else if (this == RoRo) onRoRo();
        else if (this == RuRu) onRuRu();
        else if (this == SrRs) onSrRs();
        else if (this == SiLk) onSiLk();
        else if (this == SkSk) onSkSk();
        else if (this == SlSi) onSlSi();
        else if (this == EsMx) onEsMx();
        else if (this == EsUs) onEsUs();
        else if (this == SuId) onSuId();
        else if (this == SwBi) onSwBi();
        else if (this == SwKe) onSwKe();
        else if (this == SwRw) onSwRw();
        else if (this == SwTz) onSwTz();
        else if (this == SwUg) onSwUg();
        else if (this == SvSe) onSvSe();
        else if (this == TlPh) onTlPh();
        else if (this == TaIn) onTaIn();
        else if (this == TeIn) onTeIn();
        else if (this == ThTh) onThTh();
        else if (this == TrTr) onTrTr();
        else if (this == UkUa) onUkUa();
        else if (this == UzUz) onUzUz();
        else if (this == ViVn) onViVn();
        else if (this == ZuZa) onZuZa();
        else if (this == MyMm) onMyMm();
        else if (this == SoSo) onSoSo();
        else if (this == YueHk) onYueHk();
        else if (this == EtEe) onEtEe();
        else if (this == Hmn) onHmn();
        else if (this == LgUg) onLgUg();
        else if (this == CyGb) onCyGb();
        else if (this == XhZa) onXhZa();
        else if (this == BnBd) onBnBd();
        else otherwise(Value);
    }
}
