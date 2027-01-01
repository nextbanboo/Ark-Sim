using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Debug
{
    public static ILogger s_DefaultLogger;
    public static ILogger s_Logger;

    public static ILogger unityLogger
    {
        [Rva(0x6e9c150)] [Visual] get { return default; }
    }
    public static bool developerConsoleVisible
    {
        [Rva(0x6e9c070)] [Visual] get { return default; }
        [Rva(0x6e9c1a0)] [Visual] set { }
    }
    public static bool isDebugBuild
    {
        [Rva(0x6e9c0d0)] [Visual] get { return default; }
    }
    public static DiagnosticSwitch[] diagnosticSwitches
    {
        [Rva(0x6e9c0a0)] [Visual] get { return default; }
    }
    public static ILogger logger
    {
        [Rva(0x6e9c100)] [Visual] get { return default; }
    }
    [Rva(0x6e9a5d0)] [Visual] public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration) { }
    [Rva(0x6e9a6d0)] [Visual] public static void DrawLine(Vector3 start, Vector3 end, Color color) { }
    [Rva(0x6e9a7c0)] [Visual] public static void DrawLine(Vector3 start, Vector3 end) { }
    [Rva(0x6e9a530)] [Visual] public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration, bool depthTest) { }
    [Rva(0x6e9a8c0)] [Visual] public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration) { }
    [Rva(0x6e9aba0)] [Visual] public static void DrawRay(Vector3 start, Vector3 dir, Color color) { }
    [Rva(0x6e9aaf0)] [Visual] public static void DrawRay(Vector3 start, Vector3 dir) { }
    [Rva(0x6e9a980)] [Visual] public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration, bool depthTest) { }
    [Rva(0x6e9a200)] [Visual] public static void Break() { }
    [Rva(0x6e9a490)] [Visual] public static void DebugBreak() { }
    [Rva(0x6e9ac50)] [Visual] public static unsafe int ExtractStackTraceNoAlloc(byte* buffer, int bufferMax, string projectFolder) { return default; }
    [Rva(0x6e9be70)] [Visual] public static void Log(object message) { }
    [Rva(0x6e9bdb0)] [Visual] public static void Log(object message, Object context) { }
    [Rva(0x6e9b930)] [Visual] public static void LogFormat(string format, object[] args) { }
    [Rva(0x6e9b9f0)] [Visual] public static void LogFormat(Object context, string format, object[] args) { }
    [Rva(0x6e9b660)] [Visual] public static void LogFormat(LogType logType, LogOption logOptions, Object context, string format, object[] args) { }
    [Rva(0x6e9b470)] [Visual] public static void LogError(object message) { }
    [Rva(0x6e9b3c0)] [Visual] public static void LogError(object message, Object context) { }
    [Rva(0x6e9b310)] [Visual] public static void LogErrorFormat(string format, object[] args) { }
    [Rva(0x6e9b240)] [Visual] public static void LogErrorFormat(Object context, string format, object[] args) { }
    [Rva(0x6e9a460)] [Visual] public static void ClearDeveloperConsole() { }
    [Rva(0x6e9b510)] [Visual] public static void LogException(Exception exception) { }
    [Rva(0x6e9b5b0)] [Visual] public static void LogException(Exception exception, Object context) { }
    [Rva(0x6e9bd10)] [Visual] public static void LogWarning(object message) { }
    [Rva(0x6e9bc50)] [Visual] public static void LogWarning(object message, Object context) { }
    [Rva(0x6e9bac0)] [Visual] public static void LogWarningFormat(string format, object[] args) { }
    [Rva(0x6e9bb80)] [Visual] public static void LogWarningFormat(Object context, string format, object[] args) { }
    [Rva(0x6e99d70)] [Visual] public static void Assert(bool condition) { }
    [Rva(0x6e9a060)] [Visual] public static void Assert(bool condition, Object context) { }
    [Rva(0x6e99e30)] [Visual] public static void Assert(bool condition, object message) { }
    [Rva(0x6e99ee0)] [Visual] public static void Assert(bool condition, string message) { }
    [Rva(0x6e99ca0)] [Visual] public static void Assert(bool condition, object message, Object context) { }
    [Rva(0x6e99f90)] [Visual] public static void Assert(bool condition, string message, Object context) { }
    [Rva(0x6e99bd0)] [Visual] public static void AssertFormat(bool condition, string format, object[] args) { }
    [Rva(0x6e99af0)] [Visual] public static void AssertFormat(bool condition, Object context, string format, object[] args) { }
    [Rva(0x6e9b0e0)] [Visual] public static void LogAssertion(object message) { }
    [Rva(0x6e9b180)] [Visual] public static void LogAssertion(object message, Object context) { }
    [Rva(0x6e9b020)] [Visual] public static void LogAssertionFormat(string format, object[] args) { }
    [Rva(0x6e9af50)] [Visual] public static void LogAssertionFormat(Object context, string format, object[] args) { }
    [Rva(0x6e9bf10)] [Visual] public static void OpenConsoleFile() { }
    [Rva(0x6e9aca0)] [Visual] public static DiagnosticSwitch GetDiagnosticSwitch(string name) { return default; }
    [Rva(0x6e9a230)] [Visual] public static bool CallOverridenDebugHandler(Exception exception, Object obj) { return default; }
    [Rva(0x6e9ae00)] [Visual] public static bool IsLoggingEnabled() { return default; }
    [Rva(0x6e9a130)] [Visual] public static void Assert(bool condition, string format, object[] args) { }
    [Rva(0x52acc0)] [Visual] public Debug() { }
    static Debug() { } // .cctor 0x6e9bf40: static data is imported from original memory
}
