using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HGString
{
    public static bool s_useOriginalString;
    public static Dictionary<int, string> s_int2StrDict;
    public static Dictionary<uint, string> s_uint2StrDict;
    public static Dictionary<int, string> s_int2StrDictWithTwoDigits;
    public static ListDict<FP, string> s_fp2StrDictWithOneDecimal;
    public static FP MAX_FP_WITH_ONE_DECIMAL_KEY;

    [Rva(0x6a82af0)] public static void Reset() { throw new NoImpl(0x6a82af0); }
    public static string Enum2Str<TEnum>(TEnum value) where TEnum : struct { return EnumInfoCache<TEnum>.ConvertToString(value); }
    [Rva(0x6a829b0)] public static string Int2Str(int num) { return num.ToString(System.Globalization.CultureInfo.InvariantCulture); }
    [Rva(0x6a82bb0)] public static string UInt2Str(uint num) { if (!s_uint2StrDict.TryGetValue(num, out string s)) { s = num.ToString(); s_uint2StrDict[num] = s; } return s; }
    [Rva(0x6a82860)] public static string Int2StrWithTwoDigits(int num) { throw new NoImpl(0x6a82860); }
    [Rva(0x6a82660)] public static string Fp2StrWithOneDecimal(FP num) { throw new NoImpl(0x6a82660); }
    [Rva(0x6a82480)] public static string Format(string format, string arg0) { return string.Format(format, arg0); }
    [Rva(0x6a817b0)] public static string Format(string format, int arg0) { return string.Format(format, arg0); }
    [Rva(0x6a81e40)] public static string Format(string format, int arg0, int arg1) { return string.Format(format, arg0, arg1); }
    [Rva(0x6a81f10)] public static string Format(string format, string arg0, int arg1) { return string.Format(format, arg0, arg1); }
    [Rva(0x6a81a90)] public static string Format(string format, string arg0, uint arg1) { return string.Format(format, arg0, arg1); }
    [Rva(0x6a81fe0)] public static string Format(string format, string arg0, string arg1, uint arg2) { return string.Format(format, arg0, arg1, arg2); }
    [Rva(0x6a816d0)] public static string Format(string format, string arg0, string arg1, int arg2) { return string.Format(format, arg0, arg1, arg2); }
    [Rva(0x6a81b60)] public static string Format(string format, int arg0, string arg1) { return string.Format(format, arg0, arg1); }
    [Rva(0x6a80260)] public static string Concat(string s0, int s1) { return string.Concat(s0, s1.ToString()); }
    [Rva(0x6a80a40)] public static string Concat(int s0, string s1) { return string.Concat(s0.ToString(), s1); }
    [Rva(0x6a801a0)] public static string Concat(int s0, int s1) { return string.Concat(s0.ToString(), s1.ToString()); }
    public static string Concat<TEnum>(TEnum s0, string s1) where TEnum : struct { throw new NoImpl(0x0); }
    public static string Concat<TEnum>(TEnum s0, string s1, string s2) where TEnum : struct { throw new NoImpl(0x0); }
    [Rva(0x6a81c30)] public static string Format(string format, string arg0, string arg1) { return string.Format(format, arg0, arg1); }
    [Rva(0x6a81860)] public static string Format(string format, string arg0, string arg1, string arg2) { return string.Format(format, arg0, arg1, arg2); }
    [Rva(0x6a820c0)] public static string Format(string format, string arg0, string arg1, string arg2, string arg3) { return string.Format(format, arg0, arg1, arg2, arg3); }
    [Rva(0x6a80850)] public static string Concat(string s0, string s1) { return string.Concat(s0, s1); }
    [Rva(0x6a80640)] public static string Concat(string s0, string s1, string s2) { return string.Concat(s0, s1, s2); }
    [Rva(0x6a80af0)] public static string Concat(string s0, string s1, string s2, string s3) { return string.Concat(s0, s1, s2, s3); }
    [Rva(0x6a80310)] public static string Concat(string s0, string s1, string s2, string s3, string s4) { return string.Concat(s0, s1, s2, s3, s4); }
    [Rva(0x6a814c0)] public static string Format_Unsafe(string format, string arg0) { return string.Format(format, arg0); }
    [Rva(0x6a81290)] public static string Format_Unsafe(string format, string arg0, string arg1) { return string.Format(format, arg0, arg1); }
    [Rva(0x6a81040)] public static string Format_Unsafe(string format, string arg0, string arg1, string arg2) { return string.Format(format, arg0, arg1, arg2); }
    [Rva(0x6a7f7a0)] public static string Concat_Unsafe(string s0, string s1) { return string.Concat(s0, s1); }
    [Rva(0x6a7f9c0)] public static string Concat_Unsafe(string s0, string s1, string s2) { return string.Concat(s0, s1, s2); }
    [Rva(0x6a7fbf0)] public static string Concat_Unsafe(string s0, string s1, string s2, string s3) { return string.Concat(s0, s1, s2, s3); }
    [Rva(0x6a7fe50)] public static string Concat_Unsafe(string s0, string s1, string s2, string s3, string s4) { return string.Concat(s0, s1, s2, s3, s4); }
    [Rva(0x6a80df0)] public static string FormatLog(string format, object arg0) { throw new NoImpl(0x6a80df0); }
    [Rva(0x6a80d30)] public static string FormatLog(string format, object arg0, object arg1) { throw new NoImpl(0x6a80d30); }
    [Rva(0x6a80f70)] public static string FormatLog(string format, object arg0, object arg1, object arg2) { throw new NoImpl(0x6a80f70); }
    [Rva(0x6a80ea0)] public static string FormatLog(string format, object arg0, object arg1, object arg2, object arg3) { throw new NoImpl(0x6a80ea0); }
    [Rva(0x6a82cf0)] public static void _CatchException(Exception e) { throw new NoImpl(0x6a82cf0); }
    [Rva(0x6a830f0)] public HGString() { throw new NoImpl(0x6a830f0); }
    static HGString() { } // .cctor 0x6a82e90: static data is imported from original memory
}
