using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public static partial class DLog
{
    public static ConsoleLogger s_consoleLogger;
    public static UnionLogger s_defaultLogger;
    public static ThirdPartyLogger s_externalLogger;
    public static Hypergryph.Log.LogLevel s_enabledLogLevel;
    public static Torappu.BitArray256 enabledLogChannel;

    public static bool enableLogInfo
    {
        [Rva(0x6a3d490)] [Visual] get { return default; }
    }
    static DLog() { } // .cctor 0x6a3d130: static data is imported from original memory
    [Rva(0x6a3b340)] [Visual] public static bool AddDefaultLogger(Hypergryph.Log.ILogger logger) { return default; }
    [Rva(0x6a3cb40)] [Visual] public static bool RemoveDefaultLogger(Hypergryph.Log.ILogger logger) { return default; }
    [Rva(0x6a3ccd0)] [Visual] public static void SetLogLevel(Hypergryph.Log.LogLevel level) { }
    [Rva(0x6a3b3f0)] [Visual] public static void AddLogLevel(Hypergryph.Log.LogLevel level) { }
    [Rva(0x6a3cbe0)] [Visual] public static void RemoveLogLevel(Hypergryph.Log.LogLevel level) { }
    [Rva(0x6a3b610)] [Visual] public static bool CheckLogLevel(Hypergryph.Log.LogLevel level) { return default; }
    [Rva(0x6a3cc40)] [Visual] public static void SetLogChannelEnabled(Torappu.LogChannel channel, bool val) { }
    [Rva(0x6a3b450)] [Visual] public static bool CheckLogChannelEnabled(Torappu.LogChannel channel) { return default; }
    [Rva(0x6a3b4d0)] [Visual] public static bool CheckLogLevelAndChannel(Hypergryph.Log.LogLevel level, Torappu.LogChannel channel) { return default; }
    [Rva(0x6a3c550)] [Visual] public static void Log(string message) { }
    [Rva(0x6a3c330)] [Visual] public static void Log(Torappu.LogChannel channel, string message) { }
    [Rva(0x6a3c430)] [Visual] public static void Log(Torappu.LogChannel channel, Torappu.LogColorTag color, string message) { }
    [Rva(0x6a3c780)] [Visual] public static void Log(Torappu.LogChannel channel, Torappu.LogColorTag color, Object context, string message) { }
    [Rva(0x6a3ca30)] [Visual] public static void Log(Torappu.LogChannel channel, Object context, string message) { }
    [Rva(0x6a3c240)] [Visual] public static void LogWarning(string message) { }
    [Rva(0x6a3bb20)] [Visual] public static void LogWarning(Torappu.LogChannel channel, string message) { }
    [Rva(0x6a3bc20)] [Visual] public static void LogWarning(Torappu.LogChannel channel, Torappu.LogColorTag color, string message) { }
    [Rva(0x6a3bfe0)] [Visual] public static void LogWarning(Torappu.LogChannel channel, Torappu.LogColorTag color, Object context, string message) { }
    [Rva(0x6a3bd40)] [Visual] public static void LogWarning(Torappu.LogChannel channel, Object context, string message) { }
    [Rva(0x6a3ba10)] [Visual] public static void LogImportant(Torappu.LogChannel channel, Torappu.LogColorTag color, string message) { }
    [Rva(0x6a3b770)] [Visual] public static void LogError(string message) { _Life.Log?.Invoke(message); }
    [Rva(0x6a3b670)] [Visual] public static void LogError(Torappu.LogChannel channel, string message) { _Life.Log?.Invoke(message); }
    [Rva(0x6a3b940)] [Visual] public static void LogException(Exception e) { _Life.Log?.Invoke(e.ToString()); }
    [Rva(0x6a3b860)] [Visual] public static void LogException(Object context, Exception e) { _Life.Log?.Invoke(e.ToString()); }
    [Rva(0x6a3c640)] [Visual] public static void Log(string message, Object context) { }
    [Rva(0x6a3c8a0)] [Visual] public static void Log(string message, Color color) { }
    [Rva(0x6a3c100)] [Visual] public static void LogWarning(string message, Object context) { }
    [Rva(0x6a3be50)] [Visual] public static void LogWarning(string message, Color color) { }
    [Rva(0x6a3ce70)] [Visual] public static Hypergryph.Log.LogMessage _CreateLog(Hypergryph.Log.LogLevel logLevel, Torappu.LogChannel channel, Torappu.LogColorTag colorTag, string message, Exception exception, Object context) { return default; }
    [Rva(0x6a3cd80)] [Visual] public static Hypergryph.Log.LogMessage _CreateLegacyLog(string message, Hypergryph.Log.LogLevel logLevel) { return default; }
    [Rva(0x6a3cdc0)] [Visual] public static Hypergryph.Log.LogMessage _CreateLegacyLog(string message, Hypergryph.Log.LogLevel logLevel, Color color) { return default; }
    [Rva(0x6a3cd30)] [Visual] public static bool _CheckLegacyLogEnabled(Hypergryph.Log.LogLevel logLevel) { return default; }

    public partial class UnionLogger : Hypergryph.Log.ILogger
    {
        public Torappu.ListSet<Hypergryph.Log.ILogger> m_loggers;

        [Rva(0x6a55d10)] [Visual] public bool Add(Hypergryph.Log.ILogger logger) { return default; }
        [Rva(0x6a56070)] [Visual] public bool Remove(Hypergryph.Log.ILogger logger) { return default; }
        [Rva(0x6a55d80)] [Visual] public void Log(ref Hypergryph.Log.LogMessage msg) { }
        [Rva(0x6a560d0)] [Visual] public UnionLogger() { }
    }

    public partial class ThirdPartyLogger : Hypergryph.Log.ILogger
    {
        [Rva(0x6a4c110)] [Visual] public void Log(ref Hypergryph.Log.LogMessage msg) { }
        [Rva(0x52acc0)] [Visual] public ThirdPartyLogger() { }
    }
}
