using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The ISO country code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PhoneNumberCountryCode>))]
public sealed class PhoneNumberCountryCode : OpenStringEnum<PhoneNumberCountryCode>
{
    private PhoneNumberCountryCode(string value) : base(value)
    {
    }

    public static readonly PhoneNumberCountryCode Af = new("AF");

    public static readonly PhoneNumberCountryCode Al = new("AL");

    public static readonly PhoneNumberCountryCode Dz = new("DZ");

    public static readonly PhoneNumberCountryCode As = new("AS");

    public static readonly PhoneNumberCountryCode Ad = new("AD");

    public static readonly PhoneNumberCountryCode Ao = new("AO");

    public static readonly PhoneNumberCountryCode Ai = new("AI");

    public static readonly PhoneNumberCountryCode Aq = new("AQ");

    public static readonly PhoneNumberCountryCode Ag = new("AG");

    public static readonly PhoneNumberCountryCode Ar = new("AR");

    public static readonly PhoneNumberCountryCode Am = new("AM");

    public static readonly PhoneNumberCountryCode Aw = new("AW");

    public static readonly PhoneNumberCountryCode Au = new("AU");

    public static readonly PhoneNumberCountryCode At = new("AT");

    public static readonly PhoneNumberCountryCode Az = new("AZ");

    public static readonly PhoneNumberCountryCode Bs = new("BS");

    public static readonly PhoneNumberCountryCode Bh = new("BH");

    public static readonly PhoneNumberCountryCode Bd = new("BD");

    public static readonly PhoneNumberCountryCode Bb = new("BB");

    public static readonly PhoneNumberCountryCode By = new("BY");

    public static readonly PhoneNumberCountryCode Be = new("BE");

    public static readonly PhoneNumberCountryCode Bz = new("BZ");

    public static readonly PhoneNumberCountryCode Bj = new("BJ");

    public static readonly PhoneNumberCountryCode Bm = new("BM");

    public static readonly PhoneNumberCountryCode Bt = new("BT");

    public static readonly PhoneNumberCountryCode Bo = new("BO");

    public static readonly PhoneNumberCountryCode Ba = new("BA");

    public static readonly PhoneNumberCountryCode Bw = new("BW");

    public static readonly PhoneNumberCountryCode Br = new("BR");

    public static readonly PhoneNumberCountryCode Io = new("IO");

    public static readonly PhoneNumberCountryCode Vg = new("VG");

    public static readonly PhoneNumberCountryCode Bn = new("BN");

    public static readonly PhoneNumberCountryCode Bg = new("BG");

    public static readonly PhoneNumberCountryCode Bf = new("BF");

    public static readonly PhoneNumberCountryCode Bi = new("BI");

    public static readonly PhoneNumberCountryCode Kh = new("KH");

    public static readonly PhoneNumberCountryCode Cm = new("CM");

    public static readonly PhoneNumberCountryCode Ca = new("CA");

    public static readonly PhoneNumberCountryCode Cv = new("CV");

    public static readonly PhoneNumberCountryCode Ky = new("KY");

    public static readonly PhoneNumberCountryCode Cf = new("CF");

    public static readonly PhoneNumberCountryCode Td = new("TD");

    public static readonly PhoneNumberCountryCode Cl = new("CL");

    public static readonly PhoneNumberCountryCode Cn = new("CN");

    public static readonly PhoneNumberCountryCode Cx = new("CX");

    public static readonly PhoneNumberCountryCode Cc = new("CC");

    public static readonly PhoneNumberCountryCode Co = new("CO");

    public static readonly PhoneNumberCountryCode Km = new("KM");

    public static readonly PhoneNumberCountryCode Ck = new("CK");

    public static readonly PhoneNumberCountryCode Cr = new("CR");

    public static readonly PhoneNumberCountryCode Hr = new("HR");

    public static readonly PhoneNumberCountryCode Cu = new("CU");

    public static readonly PhoneNumberCountryCode Cw = new("CW");

    public static readonly PhoneNumberCountryCode Cy = new("CY");

    public static readonly PhoneNumberCountryCode Cz = new("CZ");

    public static readonly PhoneNumberCountryCode Cd = new("CD");

    public static readonly PhoneNumberCountryCode Dk = new("DK");

    public static readonly PhoneNumberCountryCode Dj = new("DJ");

    public static readonly PhoneNumberCountryCode Dm = new("DM");

    public static readonly PhoneNumberCountryCode Do = new("DO");

    public static readonly PhoneNumberCountryCode Tl = new("TL");

    public static readonly PhoneNumberCountryCode Ec = new("EC");

    public static readonly PhoneNumberCountryCode Eg = new("EG");

    public static readonly PhoneNumberCountryCode Sv = new("SV");

    public static readonly PhoneNumberCountryCode Gq = new("GQ");

    public static readonly PhoneNumberCountryCode Er = new("ER");

    public static readonly PhoneNumberCountryCode Ee = new("EE");

    public static readonly PhoneNumberCountryCode Et = new("ET");

    public static readonly PhoneNumberCountryCode Fk = new("FK");

    public static readonly PhoneNumberCountryCode Fo = new("FO");

    public static readonly PhoneNumberCountryCode Fj = new("FJ");

    public static readonly PhoneNumberCountryCode Fi = new("FI");

    public static readonly PhoneNumberCountryCode Fr = new("FR");

    public static readonly PhoneNumberCountryCode Pf = new("PF");

    public static readonly PhoneNumberCountryCode Ga = new("GA");

    public static readonly PhoneNumberCountryCode Gm = new("GM");

    public static readonly PhoneNumberCountryCode Ge = new("GE");

    public static readonly PhoneNumberCountryCode De = new("DE");

    public static readonly PhoneNumberCountryCode Gh = new("GH");

    public static readonly PhoneNumberCountryCode Gi = new("GI");

    public static readonly PhoneNumberCountryCode Gr = new("GR");

    public static readonly PhoneNumberCountryCode Gl = new("GL");

    public static readonly PhoneNumberCountryCode Gd = new("GD");

    public static readonly PhoneNumberCountryCode Gu = new("GU");

    public static readonly PhoneNumberCountryCode Gt = new("GT");

    public static readonly PhoneNumberCountryCode Gg = new("GG");

    public static readonly PhoneNumberCountryCode Gn = new("GN");

    public static readonly PhoneNumberCountryCode Gw = new("GW");

    public static readonly PhoneNumberCountryCode Gy = new("GY");

    public static readonly PhoneNumberCountryCode Ht = new("HT");

    public static readonly PhoneNumberCountryCode Hn = new("HN");

    public static readonly PhoneNumberCountryCode Hk = new("HK");

    public static readonly PhoneNumberCountryCode Hu = new("HU");

    public static readonly PhoneNumberCountryCode IsMember = new("IS");

    public static readonly PhoneNumberCountryCode In = new("IN");

    public static readonly PhoneNumberCountryCode Id = new("ID");

    public static readonly PhoneNumberCountryCode Ir = new("IR");

    public static readonly PhoneNumberCountryCode Iq = new("IQ");

    public static readonly PhoneNumberCountryCode Ie = new("IE");

    public static readonly PhoneNumberCountryCode Im = new("IM");

    public static readonly PhoneNumberCountryCode Il = new("IL");

    public static readonly PhoneNumberCountryCode It = new("IT");

    public static readonly PhoneNumberCountryCode Ci = new("CI");

    public static readonly PhoneNumberCountryCode Jm = new("JM");

    public static readonly PhoneNumberCountryCode Jp = new("JP");

    public static readonly PhoneNumberCountryCode Je = new("JE");

    public static readonly PhoneNumberCountryCode Jo = new("JO");

    public static readonly PhoneNumberCountryCode Kz = new("KZ");

    public static readonly PhoneNumberCountryCode Ke = new("KE");

    public static readonly PhoneNumberCountryCode Ki = new("KI");

    public static readonly PhoneNumberCountryCode Kw = new("KW");

    public static readonly PhoneNumberCountryCode Kg = new("KG");

    public static readonly PhoneNumberCountryCode La = new("LA");

    public static readonly PhoneNumberCountryCode Lv = new("LV");

    public static readonly PhoneNumberCountryCode Lb = new("LB");

    public static readonly PhoneNumberCountryCode Ls = new("LS");

    public static readonly PhoneNumberCountryCode Lr = new("LR");

    public static readonly PhoneNumberCountryCode Ly = new("LY");

    public static readonly PhoneNumberCountryCode Li = new("LI");

    public static readonly PhoneNumberCountryCode Lt = new("LT");

    public static readonly PhoneNumberCountryCode Lu = new("LU");

    public static readonly PhoneNumberCountryCode Mo = new("MO");

    public static readonly PhoneNumberCountryCode Mk = new("MK");

    public static readonly PhoneNumberCountryCode Mg = new("MG");

    public static readonly PhoneNumberCountryCode Mw = new("MW");

    public static readonly PhoneNumberCountryCode My = new("MY");

    public static readonly PhoneNumberCountryCode Mv = new("MV");

    public static readonly PhoneNumberCountryCode Ml = new("ML");

    public static readonly PhoneNumberCountryCode Mt = new("MT");

    public static readonly PhoneNumberCountryCode Mh = new("MH");

    public static readonly PhoneNumberCountryCode Mr = new("MR");

    public static readonly PhoneNumberCountryCode Mu = new("MU");

    public static readonly PhoneNumberCountryCode Yt = new("YT");

    public static readonly PhoneNumberCountryCode Mx = new("MX");

    public static readonly PhoneNumberCountryCode Fm = new("FM");

    public static readonly PhoneNumberCountryCode Md = new("MD");

    public static readonly PhoneNumberCountryCode Mc = new("MC");

    public static readonly PhoneNumberCountryCode Mn = new("MN");

    public static readonly PhoneNumberCountryCode Me = new("ME");

    public static readonly PhoneNumberCountryCode Ms = new("MS");

    public static readonly PhoneNumberCountryCode Ma = new("MA");

    public static readonly PhoneNumberCountryCode Mz = new("MZ");

    public static readonly PhoneNumberCountryCode Mm = new("MM");

    public static readonly PhoneNumberCountryCode Na = new("NA");

    public static readonly PhoneNumberCountryCode Nr = new("NR");

    public static readonly PhoneNumberCountryCode Np = new("NP");

    public static readonly PhoneNumberCountryCode Nl = new("NL");

    public static readonly PhoneNumberCountryCode An = new("AN");

    public static readonly PhoneNumberCountryCode Nc = new("NC");

    public static readonly PhoneNumberCountryCode Nz = new("NZ");

    public static readonly PhoneNumberCountryCode Ni = new("NI");

    public static readonly PhoneNumberCountryCode Ne = new("NE");

    public static readonly PhoneNumberCountryCode Ng = new("NG");

    public static readonly PhoneNumberCountryCode Nu = new("NU");

    public static readonly PhoneNumberCountryCode Kp = new("KP");

    public static readonly PhoneNumberCountryCode Mp = new("MP");

    public static readonly PhoneNumberCountryCode No = new("NO");

    public static readonly PhoneNumberCountryCode Om = new("OM");

    public static readonly PhoneNumberCountryCode Pk = new("PK");

    public static readonly PhoneNumberCountryCode Pw = new("PW");

    public static readonly PhoneNumberCountryCode Pa = new("PA");

    public static readonly PhoneNumberCountryCode Pg = new("PG");

    public static readonly PhoneNumberCountryCode Py = new("PY");

    public static readonly PhoneNumberCountryCode Pe = new("PE");

    public static readonly PhoneNumberCountryCode Ph = new("PH");

    public static readonly PhoneNumberCountryCode Pn = new("PN");

    public static readonly PhoneNumberCountryCode Pl = new("PL");

    public static readonly PhoneNumberCountryCode Pt = new("PT");

    public static readonly PhoneNumberCountryCode Pr = new("PR");

    public static readonly PhoneNumberCountryCode Qa = new("QA");

    public static readonly PhoneNumberCountryCode Cg = new("CG");

    public static readonly PhoneNumberCountryCode Re = new("RE");

    public static readonly PhoneNumberCountryCode Ro = new("RO");

    public static readonly PhoneNumberCountryCode Ru = new("RU");

    public static readonly PhoneNumberCountryCode Rw = new("RW");

    public static readonly PhoneNumberCountryCode Bl = new("BL");

    public static readonly PhoneNumberCountryCode Sh = new("SH");

    public static readonly PhoneNumberCountryCode Kn = new("KN");

    public static readonly PhoneNumberCountryCode Lc = new("LC");

    public static readonly PhoneNumberCountryCode Mf = new("MF");

    public static readonly PhoneNumberCountryCode Pm = new("PM");

    public static readonly PhoneNumberCountryCode Vc = new("VC");

    public static readonly PhoneNumberCountryCode Ws = new("WS");

    public static readonly PhoneNumberCountryCode Sm = new("SM");

    public static readonly PhoneNumberCountryCode St = new("ST");

    public static readonly PhoneNumberCountryCode Sa = new("SA");

    public static readonly PhoneNumberCountryCode Sn = new("SN");

    public static readonly PhoneNumberCountryCode Rs = new("RS");

    public static readonly PhoneNumberCountryCode Sc = new("SC");

    public static readonly PhoneNumberCountryCode Sl = new("SL");

    public static readonly PhoneNumberCountryCode Sg = new("SG");

    public static readonly PhoneNumberCountryCode Sx = new("SX");

    public static readonly PhoneNumberCountryCode Sk = new("SK");

    public static readonly PhoneNumberCountryCode Si = new("SI");

    public static readonly PhoneNumberCountryCode Sb = new("SB");

    public static readonly PhoneNumberCountryCode So = new("SO");

    public static readonly PhoneNumberCountryCode Za = new("ZA");

    public static readonly PhoneNumberCountryCode Kr = new("KR");

    public static readonly PhoneNumberCountryCode Es = new("ES");

    public static readonly PhoneNumberCountryCode Lk = new("LK");

    public static readonly PhoneNumberCountryCode Sd = new("SD");

    public static readonly PhoneNumberCountryCode Sr = new("SR");

    public static readonly PhoneNumberCountryCode Sj = new("SJ");

    public static readonly PhoneNumberCountryCode Sz = new("SZ");

    public static readonly PhoneNumberCountryCode Se = new("SE");

    public static readonly PhoneNumberCountryCode Ch = new("CH");

    public static readonly PhoneNumberCountryCode Sy = new("SY");

    public static readonly PhoneNumberCountryCode Tw = new("TW");

    public static readonly PhoneNumberCountryCode Tj = new("TJ");

    public static readonly PhoneNumberCountryCode Tz = new("TZ");

    public static readonly PhoneNumberCountryCode Th = new("TH");

    public static readonly PhoneNumberCountryCode Tg = new("TG");

    public static readonly PhoneNumberCountryCode Tk = new("TK");

    public static readonly PhoneNumberCountryCode To = new("TO");

    public static readonly PhoneNumberCountryCode Tt = new("TT");

    public static readonly PhoneNumberCountryCode Tn = new("TN");

    public static readonly PhoneNumberCountryCode Tr = new("TR");

    public static readonly PhoneNumberCountryCode Tm = new("TM");

    public static readonly PhoneNumberCountryCode Tc = new("TC");

    public static readonly PhoneNumberCountryCode Tv = new("TV");

    public static readonly PhoneNumberCountryCode Vi = new("VI");

    public static readonly PhoneNumberCountryCode Ug = new("UG");

    public static readonly PhoneNumberCountryCode Ua = new("UA");

    public static readonly PhoneNumberCountryCode Ae = new("AE");

    public static readonly PhoneNumberCountryCode Gb = new("GB");

    public static readonly PhoneNumberCountryCode Us = new("US");

    public static readonly PhoneNumberCountryCode Uy = new("UY");

    public static readonly PhoneNumberCountryCode Uz = new("UZ");

    public static readonly PhoneNumberCountryCode Vu = new("VU");

    public static readonly PhoneNumberCountryCode Va = new("VA");

    public static readonly PhoneNumberCountryCode Ve = new("VE");

    public static readonly PhoneNumberCountryCode Vn = new("VN");

    public static readonly PhoneNumberCountryCode Wf = new("WF");

    public static readonly PhoneNumberCountryCode Eh = new("EH");

    public static readonly PhoneNumberCountryCode Ye = new("YE");

    public static readonly PhoneNumberCountryCode Zm = new("ZM");

    public static readonly PhoneNumberCountryCode Zw = new("ZW");

    public TResult Match<TResult>(Func<TResult> onAf,
        Func<TResult> onAl,
        Func<TResult> onDz,
        Func<TResult> onAs,
        Func<TResult> onAd,
        Func<TResult> onAo,
        Func<TResult> onAi,
        Func<TResult> onAq,
        Func<TResult> onAg,
        Func<TResult> onAr,
        Func<TResult> onAm,
        Func<TResult> onAw,
        Func<TResult> onAu,
        Func<TResult> onAt,
        Func<TResult> onAz,
        Func<TResult> onBs,
        Func<TResult> onBh,
        Func<TResult> onBd,
        Func<TResult> onBb,
        Func<TResult> onBy,
        Func<TResult> onBe,
        Func<TResult> onBz,
        Func<TResult> onBj,
        Func<TResult> onBm,
        Func<TResult> onBt,
        Func<TResult> onBo,
        Func<TResult> onBa,
        Func<TResult> onBw,
        Func<TResult> onBr,
        Func<TResult> onIo,
        Func<TResult> onVg,
        Func<TResult> onBn,
        Func<TResult> onBg,
        Func<TResult> onBf,
        Func<TResult> onBi,
        Func<TResult> onKh,
        Func<TResult> onCm,
        Func<TResult> onCa,
        Func<TResult> onCv,
        Func<TResult> onKy,
        Func<TResult> onCf,
        Func<TResult> onTd,
        Func<TResult> onCl,
        Func<TResult> onCn,
        Func<TResult> onCx,
        Func<TResult> onCc,
        Func<TResult> onCo,
        Func<TResult> onKm,
        Func<TResult> onCk,
        Func<TResult> onCr,
        Func<TResult> onHr,
        Func<TResult> onCu,
        Func<TResult> onCw,
        Func<TResult> onCy,
        Func<TResult> onCz,
        Func<TResult> onCd,
        Func<TResult> onDk,
        Func<TResult> onDj,
        Func<TResult> onDm,
        Func<TResult> onDo,
        Func<TResult> onTl,
        Func<TResult> onEc,
        Func<TResult> onEg,
        Func<TResult> onSv,
        Func<TResult> onGq,
        Func<TResult> onEr,
        Func<TResult> onEe,
        Func<TResult> onEt,
        Func<TResult> onFk,
        Func<TResult> onFo,
        Func<TResult> onFj,
        Func<TResult> onFi,
        Func<TResult> onFr,
        Func<TResult> onPf,
        Func<TResult> onGa,
        Func<TResult> onGm,
        Func<TResult> onGe,
        Func<TResult> onDe,
        Func<TResult> onGh,
        Func<TResult> onGi,
        Func<TResult> onGr,
        Func<TResult> onGl,
        Func<TResult> onGd,
        Func<TResult> onGu,
        Func<TResult> onGt,
        Func<TResult> onGg,
        Func<TResult> onGn,
        Func<TResult> onGw,
        Func<TResult> onGy,
        Func<TResult> onHt,
        Func<TResult> onHn,
        Func<TResult> onHk,
        Func<TResult> onHu,
        Func<TResult> onIsMember,
        Func<TResult> onIn,
        Func<TResult> onId,
        Func<TResult> onIr,
        Func<TResult> onIq,
        Func<TResult> onIe,
        Func<TResult> onIm,
        Func<TResult> onIl,
        Func<TResult> onIt,
        Func<TResult> onCi,
        Func<TResult> onJm,
        Func<TResult> onJp,
        Func<TResult> onJe,
        Func<TResult> onJo,
        Func<TResult> onKz,
        Func<TResult> onKe,
        Func<TResult> onKi,
        Func<TResult> onKw,
        Func<TResult> onKg,
        Func<TResult> onLa,
        Func<TResult> onLv,
        Func<TResult> onLb,
        Func<TResult> onLs,
        Func<TResult> onLr,
        Func<TResult> onLy,
        Func<TResult> onLi,
        Func<TResult> onLt,
        Func<TResult> onLu,
        Func<TResult> onMo,
        Func<TResult> onMk,
        Func<TResult> onMg,
        Func<TResult> onMw,
        Func<TResult> onMy,
        Func<TResult> onMv,
        Func<TResult> onMl,
        Func<TResult> onMt,
        Func<TResult> onMh,
        Func<TResult> onMr,
        Func<TResult> onMu,
        Func<TResult> onYt,
        Func<TResult> onMx,
        Func<TResult> onFm,
        Func<TResult> onMd,
        Func<TResult> onMc,
        Func<TResult> onMn,
        Func<TResult> onMe,
        Func<TResult> onMs,
        Func<TResult> onMa,
        Func<TResult> onMz,
        Func<TResult> onMm,
        Func<TResult> onNa,
        Func<TResult> onNr,
        Func<TResult> onNp,
        Func<TResult> onNl,
        Func<TResult> onAn,
        Func<TResult> onNc,
        Func<TResult> onNz,
        Func<TResult> onNi,
        Func<TResult> onNe,
        Func<TResult> onNg,
        Func<TResult> onNu,
        Func<TResult> onKp,
        Func<TResult> onMp,
        Func<TResult> onNo,
        Func<TResult> onOm,
        Func<TResult> onPk,
        Func<TResult> onPw,
        Func<TResult> onPa,
        Func<TResult> onPg,
        Func<TResult> onPy,
        Func<TResult> onPe,
        Func<TResult> onPh,
        Func<TResult> onPn,
        Func<TResult> onPl,
        Func<TResult> onPt,
        Func<TResult> onPr,
        Func<TResult> onQa,
        Func<TResult> onCg,
        Func<TResult> onRe,
        Func<TResult> onRo,
        Func<TResult> onRu,
        Func<TResult> onRw,
        Func<TResult> onBl,
        Func<TResult> onSh,
        Func<TResult> onKn,
        Func<TResult> onLc,
        Func<TResult> onMf,
        Func<TResult> onPm,
        Func<TResult> onVc,
        Func<TResult> onWs,
        Func<TResult> onSm,
        Func<TResult> onSt,
        Func<TResult> onSa,
        Func<TResult> onSn,
        Func<TResult> onRs,
        Func<TResult> onSc,
        Func<TResult> onSl,
        Func<TResult> onSg,
        Func<TResult> onSx,
        Func<TResult> onSk,
        Func<TResult> onSi,
        Func<TResult> onSb,
        Func<TResult> onSo,
        Func<TResult> onZa,
        Func<TResult> onKr,
        Func<TResult> onEs,
        Func<TResult> onLk,
        Func<TResult> onSd,
        Func<TResult> onSr,
        Func<TResult> onSj,
        Func<TResult> onSz,
        Func<TResult> onSe,
        Func<TResult> onCh,
        Func<TResult> onSy,
        Func<TResult> onTw,
        Func<TResult> onTj,
        Func<TResult> onTz,
        Func<TResult> onTh,
        Func<TResult> onTg,
        Func<TResult> onTk,
        Func<TResult> onTo,
        Func<TResult> onTt,
        Func<TResult> onTn,
        Func<TResult> onTr,
        Func<TResult> onTm,
        Func<TResult> onTc,
        Func<TResult> onTv,
        Func<TResult> onVi,
        Func<TResult> onUg,
        Func<TResult> onUa,
        Func<TResult> onAe,
        Func<TResult> onGb,
        Func<TResult> onUs,
        Func<TResult> onUy,
        Func<TResult> onUz,
        Func<TResult> onVu,
        Func<TResult> onVa,
        Func<TResult> onVe,
        Func<TResult> onVn,
        Func<TResult> onWf,
        Func<TResult> onEh,
        Func<TResult> onYe,
        Func<TResult> onZm,
        Func<TResult> onZw,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Af => onAf(),
            _ when this == Al => onAl(),
            _ when this == Dz => onDz(),
            _ when this == As => onAs(),
            _ when this == Ad => onAd(),
            _ when this == Ao => onAo(),
            _ when this == Ai => onAi(),
            _ when this == Aq => onAq(),
            _ when this == Ag => onAg(),
            _ when this == Ar => onAr(),
            _ when this == Am => onAm(),
            _ when this == Aw => onAw(),
            _ when this == Au => onAu(),
            _ when this == At => onAt(),
            _ when this == Az => onAz(),
            _ when this == Bs => onBs(),
            _ when this == Bh => onBh(),
            _ when this == Bd => onBd(),
            _ when this == Bb => onBb(),
            _ when this == By => onBy(),
            _ when this == Be => onBe(),
            _ when this == Bz => onBz(),
            _ when this == Bj => onBj(),
            _ when this == Bm => onBm(),
            _ when this == Bt => onBt(),
            _ when this == Bo => onBo(),
            _ when this == Ba => onBa(),
            _ when this == Bw => onBw(),
            _ when this == Br => onBr(),
            _ when this == Io => onIo(),
            _ when this == Vg => onVg(),
            _ when this == Bn => onBn(),
            _ when this == Bg => onBg(),
            _ when this == Bf => onBf(),
            _ when this == Bi => onBi(),
            _ when this == Kh => onKh(),
            _ when this == Cm => onCm(),
            _ when this == Ca => onCa(),
            _ when this == Cv => onCv(),
            _ when this == Ky => onKy(),
            _ when this == Cf => onCf(),
            _ when this == Td => onTd(),
            _ when this == Cl => onCl(),
            _ when this == Cn => onCn(),
            _ when this == Cx => onCx(),
            _ when this == Cc => onCc(),
            _ when this == Co => onCo(),
            _ when this == Km => onKm(),
            _ when this == Ck => onCk(),
            _ when this == Cr => onCr(),
            _ when this == Hr => onHr(),
            _ when this == Cu => onCu(),
            _ when this == Cw => onCw(),
            _ when this == Cy => onCy(),
            _ when this == Cz => onCz(),
            _ when this == Cd => onCd(),
            _ when this == Dk => onDk(),
            _ when this == Dj => onDj(),
            _ when this == Dm => onDm(),
            _ when this == Do => onDo(),
            _ when this == Tl => onTl(),
            _ when this == Ec => onEc(),
            _ when this == Eg => onEg(),
            _ when this == Sv => onSv(),
            _ when this == Gq => onGq(),
            _ when this == Er => onEr(),
            _ when this == Ee => onEe(),
            _ when this == Et => onEt(),
            _ when this == Fk => onFk(),
            _ when this == Fo => onFo(),
            _ when this == Fj => onFj(),
            _ when this == Fi => onFi(),
            _ when this == Fr => onFr(),
            _ when this == Pf => onPf(),
            _ when this == Ga => onGa(),
            _ when this == Gm => onGm(),
            _ when this == Ge => onGe(),
            _ when this == De => onDe(),
            _ when this == Gh => onGh(),
            _ when this == Gi => onGi(),
            _ when this == Gr => onGr(),
            _ when this == Gl => onGl(),
            _ when this == Gd => onGd(),
            _ when this == Gu => onGu(),
            _ when this == Gt => onGt(),
            _ when this == Gg => onGg(),
            _ when this == Gn => onGn(),
            _ when this == Gw => onGw(),
            _ when this == Gy => onGy(),
            _ when this == Ht => onHt(),
            _ when this == Hn => onHn(),
            _ when this == Hk => onHk(),
            _ when this == Hu => onHu(),
            _ when this == IsMember => onIsMember(),
            _ when this == In => onIn(),
            _ when this == Id => onId(),
            _ when this == Ir => onIr(),
            _ when this == Iq => onIq(),
            _ when this == Ie => onIe(),
            _ when this == Im => onIm(),
            _ when this == Il => onIl(),
            _ when this == It => onIt(),
            _ when this == Ci => onCi(),
            _ when this == Jm => onJm(),
            _ when this == Jp => onJp(),
            _ when this == Je => onJe(),
            _ when this == Jo => onJo(),
            _ when this == Kz => onKz(),
            _ when this == Ke => onKe(),
            _ when this == Ki => onKi(),
            _ when this == Kw => onKw(),
            _ when this == Kg => onKg(),
            _ when this == La => onLa(),
            _ when this == Lv => onLv(),
            _ when this == Lb => onLb(),
            _ when this == Ls => onLs(),
            _ when this == Lr => onLr(),
            _ when this == Ly => onLy(),
            _ when this == Li => onLi(),
            _ when this == Lt => onLt(),
            _ when this == Lu => onLu(),
            _ when this == Mo => onMo(),
            _ when this == Mk => onMk(),
            _ when this == Mg => onMg(),
            _ when this == Mw => onMw(),
            _ when this == My => onMy(),
            _ when this == Mv => onMv(),
            _ when this == Ml => onMl(),
            _ when this == Mt => onMt(),
            _ when this == Mh => onMh(),
            _ when this == Mr => onMr(),
            _ when this == Mu => onMu(),
            _ when this == Yt => onYt(),
            _ when this == Mx => onMx(),
            _ when this == Fm => onFm(),
            _ when this == Md => onMd(),
            _ when this == Mc => onMc(),
            _ when this == Mn => onMn(),
            _ when this == Me => onMe(),
            _ when this == Ms => onMs(),
            _ when this == Ma => onMa(),
            _ when this == Mz => onMz(),
            _ when this == Mm => onMm(),
            _ when this == Na => onNa(),
            _ when this == Nr => onNr(),
            _ when this == Np => onNp(),
            _ when this == Nl => onNl(),
            _ when this == An => onAn(),
            _ when this == Nc => onNc(),
            _ when this == Nz => onNz(),
            _ when this == Ni => onNi(),
            _ when this == Ne => onNe(),
            _ when this == Ng => onNg(),
            _ when this == Nu => onNu(),
            _ when this == Kp => onKp(),
            _ when this == Mp => onMp(),
            _ when this == No => onNo(),
            _ when this == Om => onOm(),
            _ when this == Pk => onPk(),
            _ when this == Pw => onPw(),
            _ when this == Pa => onPa(),
            _ when this == Pg => onPg(),
            _ when this == Py => onPy(),
            _ when this == Pe => onPe(),
            _ when this == Ph => onPh(),
            _ when this == Pn => onPn(),
            _ when this == Pl => onPl(),
            _ when this == Pt => onPt(),
            _ when this == Pr => onPr(),
            _ when this == Qa => onQa(),
            _ when this == Cg => onCg(),
            _ when this == Re => onRe(),
            _ when this == Ro => onRo(),
            _ when this == Ru => onRu(),
            _ when this == Rw => onRw(),
            _ when this == Bl => onBl(),
            _ when this == Sh => onSh(),
            _ when this == Kn => onKn(),
            _ when this == Lc => onLc(),
            _ when this == Mf => onMf(),
            _ when this == Pm => onPm(),
            _ when this == Vc => onVc(),
            _ when this == Ws => onWs(),
            _ when this == Sm => onSm(),
            _ when this == St => onSt(),
            _ when this == Sa => onSa(),
            _ when this == Sn => onSn(),
            _ when this == Rs => onRs(),
            _ when this == Sc => onSc(),
            _ when this == Sl => onSl(),
            _ when this == Sg => onSg(),
            _ when this == Sx => onSx(),
            _ when this == Sk => onSk(),
            _ when this == Si => onSi(),
            _ when this == Sb => onSb(),
            _ when this == So => onSo(),
            _ when this == Za => onZa(),
            _ when this == Kr => onKr(),
            _ when this == Es => onEs(),
            _ when this == Lk => onLk(),
            _ when this == Sd => onSd(),
            _ when this == Sr => onSr(),
            _ when this == Sj => onSj(),
            _ when this == Sz => onSz(),
            _ when this == Se => onSe(),
            _ when this == Ch => onCh(),
            _ when this == Sy => onSy(),
            _ when this == Tw => onTw(),
            _ when this == Tj => onTj(),
            _ when this == Tz => onTz(),
            _ when this == Th => onTh(),
            _ when this == Tg => onTg(),
            _ when this == Tk => onTk(),
            _ when this == To => onTo(),
            _ when this == Tt => onTt(),
            _ when this == Tn => onTn(),
            _ when this == Tr => onTr(),
            _ when this == Tm => onTm(),
            _ when this == Tc => onTc(),
            _ when this == Tv => onTv(),
            _ when this == Vi => onVi(),
            _ when this == Ug => onUg(),
            _ when this == Ua => onUa(),
            _ when this == Ae => onAe(),
            _ when this == Gb => onGb(),
            _ when this == Us => onUs(),
            _ when this == Uy => onUy(),
            _ when this == Uz => onUz(),
            _ when this == Vu => onVu(),
            _ when this == Va => onVa(),
            _ when this == Ve => onVe(),
            _ when this == Vn => onVn(),
            _ when this == Wf => onWf(),
            _ when this == Eh => onEh(),
            _ when this == Ye => onYe(),
            _ when this == Zm => onZm(),
            _ when this == Zw => onZw(),
            _ => otherwise(Value)
        };

    public void Match(Action onAf,
        Action onAl,
        Action onDz,
        Action onAs,
        Action onAd,
        Action onAo,
        Action onAi,
        Action onAq,
        Action onAg,
        Action onAr,
        Action onAm,
        Action onAw,
        Action onAu,
        Action onAt,
        Action onAz,
        Action onBs,
        Action onBh,
        Action onBd,
        Action onBb,
        Action onBy,
        Action onBe,
        Action onBz,
        Action onBj,
        Action onBm,
        Action onBt,
        Action onBo,
        Action onBa,
        Action onBw,
        Action onBr,
        Action onIo,
        Action onVg,
        Action onBn,
        Action onBg,
        Action onBf,
        Action onBi,
        Action onKh,
        Action onCm,
        Action onCa,
        Action onCv,
        Action onKy,
        Action onCf,
        Action onTd,
        Action onCl,
        Action onCn,
        Action onCx,
        Action onCc,
        Action onCo,
        Action onKm,
        Action onCk,
        Action onCr,
        Action onHr,
        Action onCu,
        Action onCw,
        Action onCy,
        Action onCz,
        Action onCd,
        Action onDk,
        Action onDj,
        Action onDm,
        Action onDo,
        Action onTl,
        Action onEc,
        Action onEg,
        Action onSv,
        Action onGq,
        Action onEr,
        Action onEe,
        Action onEt,
        Action onFk,
        Action onFo,
        Action onFj,
        Action onFi,
        Action onFr,
        Action onPf,
        Action onGa,
        Action onGm,
        Action onGe,
        Action onDe,
        Action onGh,
        Action onGi,
        Action onGr,
        Action onGl,
        Action onGd,
        Action onGu,
        Action onGt,
        Action onGg,
        Action onGn,
        Action onGw,
        Action onGy,
        Action onHt,
        Action onHn,
        Action onHk,
        Action onHu,
        Action onIsMember,
        Action onIn,
        Action onId,
        Action onIr,
        Action onIq,
        Action onIe,
        Action onIm,
        Action onIl,
        Action onIt,
        Action onCi,
        Action onJm,
        Action onJp,
        Action onJe,
        Action onJo,
        Action onKz,
        Action onKe,
        Action onKi,
        Action onKw,
        Action onKg,
        Action onLa,
        Action onLv,
        Action onLb,
        Action onLs,
        Action onLr,
        Action onLy,
        Action onLi,
        Action onLt,
        Action onLu,
        Action onMo,
        Action onMk,
        Action onMg,
        Action onMw,
        Action onMy,
        Action onMv,
        Action onMl,
        Action onMt,
        Action onMh,
        Action onMr,
        Action onMu,
        Action onYt,
        Action onMx,
        Action onFm,
        Action onMd,
        Action onMc,
        Action onMn,
        Action onMe,
        Action onMs,
        Action onMa,
        Action onMz,
        Action onMm,
        Action onNa,
        Action onNr,
        Action onNp,
        Action onNl,
        Action onAn,
        Action onNc,
        Action onNz,
        Action onNi,
        Action onNe,
        Action onNg,
        Action onNu,
        Action onKp,
        Action onMp,
        Action onNo,
        Action onOm,
        Action onPk,
        Action onPw,
        Action onPa,
        Action onPg,
        Action onPy,
        Action onPe,
        Action onPh,
        Action onPn,
        Action onPl,
        Action onPt,
        Action onPr,
        Action onQa,
        Action onCg,
        Action onRe,
        Action onRo,
        Action onRu,
        Action onRw,
        Action onBl,
        Action onSh,
        Action onKn,
        Action onLc,
        Action onMf,
        Action onPm,
        Action onVc,
        Action onWs,
        Action onSm,
        Action onSt,
        Action onSa,
        Action onSn,
        Action onRs,
        Action onSc,
        Action onSl,
        Action onSg,
        Action onSx,
        Action onSk,
        Action onSi,
        Action onSb,
        Action onSo,
        Action onZa,
        Action onKr,
        Action onEs,
        Action onLk,
        Action onSd,
        Action onSr,
        Action onSj,
        Action onSz,
        Action onSe,
        Action onCh,
        Action onSy,
        Action onTw,
        Action onTj,
        Action onTz,
        Action onTh,
        Action onTg,
        Action onTk,
        Action onTo,
        Action onTt,
        Action onTn,
        Action onTr,
        Action onTm,
        Action onTc,
        Action onTv,
        Action onVi,
        Action onUg,
        Action onUa,
        Action onAe,
        Action onGb,
        Action onUs,
        Action onUy,
        Action onUz,
        Action onVu,
        Action onVa,
        Action onVe,
        Action onVn,
        Action onWf,
        Action onEh,
        Action onYe,
        Action onZm,
        Action onZw,
        Action<string> otherwise)
    {
        if (this == Af) onAf();
        else if (this == Al) onAl();
        else if (this == Dz) onDz();
        else if (this == As) onAs();
        else if (this == Ad) onAd();
        else if (this == Ao) onAo();
        else if (this == Ai) onAi();
        else if (this == Aq) onAq();
        else if (this == Ag) onAg();
        else if (this == Ar) onAr();
        else if (this == Am) onAm();
        else if (this == Aw) onAw();
        else if (this == Au) onAu();
        else if (this == At) onAt();
        else if (this == Az) onAz();
        else if (this == Bs) onBs();
        else if (this == Bh) onBh();
        else if (this == Bd) onBd();
        else if (this == Bb) onBb();
        else if (this == By) onBy();
        else if (this == Be) onBe();
        else if (this == Bz) onBz();
        else if (this == Bj) onBj();
        else if (this == Bm) onBm();
        else if (this == Bt) onBt();
        else if (this == Bo) onBo();
        else if (this == Ba) onBa();
        else if (this == Bw) onBw();
        else if (this == Br) onBr();
        else if (this == Io) onIo();
        else if (this == Vg) onVg();
        else if (this == Bn) onBn();
        else if (this == Bg) onBg();
        else if (this == Bf) onBf();
        else if (this == Bi) onBi();
        else if (this == Kh) onKh();
        else if (this == Cm) onCm();
        else if (this == Ca) onCa();
        else if (this == Cv) onCv();
        else if (this == Ky) onKy();
        else if (this == Cf) onCf();
        else if (this == Td) onTd();
        else if (this == Cl) onCl();
        else if (this == Cn) onCn();
        else if (this == Cx) onCx();
        else if (this == Cc) onCc();
        else if (this == Co) onCo();
        else if (this == Km) onKm();
        else if (this == Ck) onCk();
        else if (this == Cr) onCr();
        else if (this == Hr) onHr();
        else if (this == Cu) onCu();
        else if (this == Cw) onCw();
        else if (this == Cy) onCy();
        else if (this == Cz) onCz();
        else if (this == Cd) onCd();
        else if (this == Dk) onDk();
        else if (this == Dj) onDj();
        else if (this == Dm) onDm();
        else if (this == Do) onDo();
        else if (this == Tl) onTl();
        else if (this == Ec) onEc();
        else if (this == Eg) onEg();
        else if (this == Sv) onSv();
        else if (this == Gq) onGq();
        else if (this == Er) onEr();
        else if (this == Ee) onEe();
        else if (this == Et) onEt();
        else if (this == Fk) onFk();
        else if (this == Fo) onFo();
        else if (this == Fj) onFj();
        else if (this == Fi) onFi();
        else if (this == Fr) onFr();
        else if (this == Pf) onPf();
        else if (this == Ga) onGa();
        else if (this == Gm) onGm();
        else if (this == Ge) onGe();
        else if (this == De) onDe();
        else if (this == Gh) onGh();
        else if (this == Gi) onGi();
        else if (this == Gr) onGr();
        else if (this == Gl) onGl();
        else if (this == Gd) onGd();
        else if (this == Gu) onGu();
        else if (this == Gt) onGt();
        else if (this == Gg) onGg();
        else if (this == Gn) onGn();
        else if (this == Gw) onGw();
        else if (this == Gy) onGy();
        else if (this == Ht) onHt();
        else if (this == Hn) onHn();
        else if (this == Hk) onHk();
        else if (this == Hu) onHu();
        else if (this == IsMember) onIsMember();
        else if (this == In) onIn();
        else if (this == Id) onId();
        else if (this == Ir) onIr();
        else if (this == Iq) onIq();
        else if (this == Ie) onIe();
        else if (this == Im) onIm();
        else if (this == Il) onIl();
        else if (this == It) onIt();
        else if (this == Ci) onCi();
        else if (this == Jm) onJm();
        else if (this == Jp) onJp();
        else if (this == Je) onJe();
        else if (this == Jo) onJo();
        else if (this == Kz) onKz();
        else if (this == Ke) onKe();
        else if (this == Ki) onKi();
        else if (this == Kw) onKw();
        else if (this == Kg) onKg();
        else if (this == La) onLa();
        else if (this == Lv) onLv();
        else if (this == Lb) onLb();
        else if (this == Ls) onLs();
        else if (this == Lr) onLr();
        else if (this == Ly) onLy();
        else if (this == Li) onLi();
        else if (this == Lt) onLt();
        else if (this == Lu) onLu();
        else if (this == Mo) onMo();
        else if (this == Mk) onMk();
        else if (this == Mg) onMg();
        else if (this == Mw) onMw();
        else if (this == My) onMy();
        else if (this == Mv) onMv();
        else if (this == Ml) onMl();
        else if (this == Mt) onMt();
        else if (this == Mh) onMh();
        else if (this == Mr) onMr();
        else if (this == Mu) onMu();
        else if (this == Yt) onYt();
        else if (this == Mx) onMx();
        else if (this == Fm) onFm();
        else if (this == Md) onMd();
        else if (this == Mc) onMc();
        else if (this == Mn) onMn();
        else if (this == Me) onMe();
        else if (this == Ms) onMs();
        else if (this == Ma) onMa();
        else if (this == Mz) onMz();
        else if (this == Mm) onMm();
        else if (this == Na) onNa();
        else if (this == Nr) onNr();
        else if (this == Np) onNp();
        else if (this == Nl) onNl();
        else if (this == An) onAn();
        else if (this == Nc) onNc();
        else if (this == Nz) onNz();
        else if (this == Ni) onNi();
        else if (this == Ne) onNe();
        else if (this == Ng) onNg();
        else if (this == Nu) onNu();
        else if (this == Kp) onKp();
        else if (this == Mp) onMp();
        else if (this == No) onNo();
        else if (this == Om) onOm();
        else if (this == Pk) onPk();
        else if (this == Pw) onPw();
        else if (this == Pa) onPa();
        else if (this == Pg) onPg();
        else if (this == Py) onPy();
        else if (this == Pe) onPe();
        else if (this == Ph) onPh();
        else if (this == Pn) onPn();
        else if (this == Pl) onPl();
        else if (this == Pt) onPt();
        else if (this == Pr) onPr();
        else if (this == Qa) onQa();
        else if (this == Cg) onCg();
        else if (this == Re) onRe();
        else if (this == Ro) onRo();
        else if (this == Ru) onRu();
        else if (this == Rw) onRw();
        else if (this == Bl) onBl();
        else if (this == Sh) onSh();
        else if (this == Kn) onKn();
        else if (this == Lc) onLc();
        else if (this == Mf) onMf();
        else if (this == Pm) onPm();
        else if (this == Vc) onVc();
        else if (this == Ws) onWs();
        else if (this == Sm) onSm();
        else if (this == St) onSt();
        else if (this == Sa) onSa();
        else if (this == Sn) onSn();
        else if (this == Rs) onRs();
        else if (this == Sc) onSc();
        else if (this == Sl) onSl();
        else if (this == Sg) onSg();
        else if (this == Sx) onSx();
        else if (this == Sk) onSk();
        else if (this == Si) onSi();
        else if (this == Sb) onSb();
        else if (this == So) onSo();
        else if (this == Za) onZa();
        else if (this == Kr) onKr();
        else if (this == Es) onEs();
        else if (this == Lk) onLk();
        else if (this == Sd) onSd();
        else if (this == Sr) onSr();
        else if (this == Sj) onSj();
        else if (this == Sz) onSz();
        else if (this == Se) onSe();
        else if (this == Ch) onCh();
        else if (this == Sy) onSy();
        else if (this == Tw) onTw();
        else if (this == Tj) onTj();
        else if (this == Tz) onTz();
        else if (this == Th) onTh();
        else if (this == Tg) onTg();
        else if (this == Tk) onTk();
        else if (this == To) onTo();
        else if (this == Tt) onTt();
        else if (this == Tn) onTn();
        else if (this == Tr) onTr();
        else if (this == Tm) onTm();
        else if (this == Tc) onTc();
        else if (this == Tv) onTv();
        else if (this == Vi) onVi();
        else if (this == Ug) onUg();
        else if (this == Ua) onUa();
        else if (this == Ae) onAe();
        else if (this == Gb) onGb();
        else if (this == Us) onUs();
        else if (this == Uy) onUy();
        else if (this == Uz) onUz();
        else if (this == Vu) onVu();
        else if (this == Va) onVa();
        else if (this == Ve) onVe();
        else if (this == Vn) onVn();
        else if (this == Wf) onWf();
        else if (this == Eh) onEh();
        else if (this == Ye) onYe();
        else if (this == Zm) onZm();
        else if (this == Zw) onZw();
        else otherwise(Value);
    }
}
