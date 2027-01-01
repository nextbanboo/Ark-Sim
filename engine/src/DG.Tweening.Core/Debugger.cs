using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core;

public static partial class Debugger
{
    public static int _logPriority;
    public const string _LogPrefix = "<color=#0099bc><b>DOTWEEN ► </b></color>";

    public static int logPriority
    {
        [Rva(0x4512460)] [Visual] get { return default; }
    }
    [Rva(0x4512240)] [Visual] public static void Log(object message) { }
    [Rva(0x4512050)] [Visual] public static void LogWarning(object message, Tween t) { }
    [Rva(0x45117a0)] [Visual] public static void LogError(object message, Tween t) { }
    [Rva(0x4511cc0)] [Visual] public static void LogSafeModeCapturedError(object message, Tween t) { }
    [Rva(0x4511bb0)] [Visual] public static void LogReport(object message) { }
    [Rva(0x4511f40)] [Visual] public static void LogSafeModeReport(object message) { }
    [Rva(0x4511990)] [Visual] public static void LogInvalidTween(Tween t) { }
    [Rva(0x4511a90)] [Visual] public static void LogNestedTween(Tween t) { }
    [Rva(0x4511b10)] [Visual] public static void LogNullTween(Tween t) { }
    [Rva(0x4511ad0)] [Visual] public static void LogNonPathTween(Tween t) { }
    [Rva(0x45119d0)] [Visual] public static void LogMissingMaterialProperty(string propertyName) { }
    [Rva(0x4511a20)] [Visual] public static void LogMissingMaterialProperty(int propertyId) { }
    [Rva(0x4511b50)] [Visual] public static void LogRemoveActiveTweenError(string errorInfo, Tween t) { }
    [Rva(0x4511740)] [Visual] public static void LogAddActiveTweenError(string errorInfo, Tween t) { }
    [Rva(0x4512370)] [Visual] public static void SetLogPriority(LogBehaviour logBehaviour) { }
    [Rva(0x45123d0)] [Visual] public static bool ShouldLogSafeModeCapturedError() { return default; }
    [Rva(0x45116f0)] [Visual] public static string GetDebugDataMessage(Tween t) { return default; }
    [Rva(0x4511520)] [Visual] public static void AddDebugDataToMessage(ref string message, Tween t) { }
}
