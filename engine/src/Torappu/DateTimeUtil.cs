using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class DateTimeUtil
{
    public static DateTime EMPTY_DATETIME;
    public const int UTC_BIAS_HOURS = 8;
    public const long SECS_PER_DAY = 86400;
    public static DateTime START_TIME;
    public static long s_testTimeBias;
    public static long s_serverTimeBias;
    public static OneFrameCache<DateTime> s_curTimeCache;

    public static DateTime currentTime
    {
        [Rva(0x6a3e8e0)] get { throw new NoImpl(0x6a3e8e0); }
    }
    public static long timeStampNow
    {
        [Rva(0x6a3ea50)] get { throw new NoImpl(0x6a3ea50); }
    }
    [Rva(0x6a3e4b0)] public static DateTime TimeStampToDateTime(long timeStamp) { throw new NoImpl(0x6a3e4b0); }
    [Rva(0x6a3d790)] public static long DateTimeToTimeStamp(DateTime dateTime) { throw new NoImpl(0x6a3d790); }
    [Rva(0x6a3e440)] public static void SyncTime(long serverTs) { throw new NoImpl(0x6a3e440); }
    [Rva(0x842490)] public static int GetUTCBiasHours() { return 8; }
    [Rva(0x6a3e620)] public static DateTime _CurrentTimeWithServerBias() { throw new NoImpl(0x6a3e620); }
    [Rva(0x6a3e570)] public static DateTime _CurrentTimeDeviceUTC8() { throw new NoImpl(0x6a3e570); }
    [Rva(0x6a3dbd0)] public static DateTime GetCurrentDeviceTime() { throw new NoImpl(0x6a3dbd0); }
    [Rva(0x6a3dce0)] public static bool IsSameDay(DateTime d1, DateTime d2) { throw new NoImpl(0x6a3dce0); }
    [Rva(0x6a3e020)] public static bool IsSameWeek(DateTime d1, DateTime d2) { throw new NoImpl(0x6a3e020); }
    [Rva(0x6a3e6c0)] public static bool _InternalIsSameWeek(DateTime bigDateTime, DateTime smallDateTime) { throw new NoImpl(0x6a3e6c0); }
    [Rva(0x6a3d510)] public static void CalcDeltaGameDay(in DateTime d1, in DateTime d2, out int deltaDay, out int deltaDayInSameYear) { throw new NoImpl(0x6a3d510); }
    [Rva(0x6a3d850)] public static int DeltaDayInSameYear(in DateTime d1, in DateTime d2) { throw new NoImpl(0x6a3d850); }
    [Rva(0x6a3d8d0)] public static int DeltaNatureDays(DateTime lhs, DateTime rhs) { throw new NoImpl(0x6a3d8d0); }
    [Rva(0x6a3df80)] public static bool IsSameNatureDay(DateTime d1, DateTime d2) { throw new NoImpl(0x6a3df80); }
    [Rva(0x6a3dc10)] public static DateTime GetNextCrossDayTime(DateTime fromTime) { throw new NoImpl(0x6a3dc10); }
    [Rva(0x6a3dad0)] public static DateTime GetCurrentCrossDayTime(DateTime fromTime) { throw new NoImpl(0x6a3dad0); }
    [Rva(0x6a3e380)] public static DateTime Min(DateTime d1, DateTime d2) { throw new NoImpl(0x6a3e380); }
    [Rva(0x6a3e3e0)] public static void SetTimeBiasForTestEnv(long biasSeconds) { throw new NoImpl(0x6a3e3e0); }
    static DateTimeUtil() { } // .cctor 0x6a3e800: static data is imported from original memory
}
