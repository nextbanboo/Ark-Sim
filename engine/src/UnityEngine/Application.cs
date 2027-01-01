using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Application
{
    public static LowMemoryCallback lowMemory;
    public static LogCallback s_LogCallbackHandler;
    public static LogCallback s_LogCallbackHandlerThreaded;
    public static Action<bool> focusChanged;
    public static Action<string> deepLinkActivated;
    public static Func<bool> wantsToQuit;
    public static Action quitting;
    public static Action unloading;
    public static LogCallback s_RegisterLogCallbackDeprecated;
    public static LogCallback logMessageReceived;
    public static LogCallback logMessageReceivedThreaded;

    public static bool isPlaying
    {
        [Rva(0x6e93510)] [Visual] get { return default; }
    }
    public static bool isFocused
    {
        [Rva(0x6e93470)] [Visual] get { return default; }
    }
    public static bool runInBackground
    {
        [Rva(0x6e935d0)] [Visual] get { return default; }
    }
    public static bool isBatchMode
    {
        [Rva(0x6e93440)] [Visual] get { return default; }
    }
    public static string dataPath
    {
        [Rva(0x6e933b0)] [Visual] get { return default; }
    }
    public static string streamingAssetsPath
    {
        [Rva(0x6e93600)] [Visual] get { return default; }
    }
    public static string persistentDataPath
    {
        [Rva(0x6e93540)] [Visual] get { return default; }
    }
    public static string temporaryCachePath
    {
        [Rva(0x6e93660)] [Visual] get { return default; }
    }
    public static string unityVersion
    {
        [Rva(0x6e93690)] [Visual] get { return default; }
    }
    public static string version
    {
        [Rva(0x6e936c0)] [Visual] get { return default; }
    }
    public static string identifier
    {
        [Rva(0x6e933e0)] [Visual] get { return default; }
    }
    public static string productName
    {
        [Rva(0x6e935a0)] [Visual] get { return default; }
    }
    public static int targetFrameRate
    {
        [Rva(0x6e93b10)] [Visual] set { }
    }
    public static RuntimePlatform platform
    {
        [Rva(0x6e93570)] [Visual] get { return default; }
    }
    public static bool isMobilePlatform
    {
        [Rva(0x6e934a0)] [Visual] get { return default; }
    }
    public static SystemLanguage systemLanguage
    {
        [Rva(0x6e93630)] [Visual] get { return default; }
    }
    public static NetworkReachability internetReachability
    {
        [Rva(0x6e93410)] [Visual] get { return default; }
    }
    public static bool isEditor
    {
        [Rva(0x6387520)] [Visual] get { return default; }
    }
    [Rva(0x6e92a40)] [Visual] public static void Quit(int exitCode) { }
    [Rva(0x6e92a80)] [Visual] public static void Quit() { }
    [Rva(0x6e92a00)] [Visual] public static void OpenURL(string url) { }
    [Rva(0x6e92f10)] [Visual] public static void SetLogCallbackDefined(bool defined) { }
    [Rva(0x6e92610)] [Visual] public static void CallLowMemory() { }
    [Rva(0x6e92550)] [Visual] public static void CallLogCallback(string logString, string stackTrace, LogType type, bool invokedOnMainThread) { }
    [Rva(0x6e92660)] [Visual] public static void CaptureScreenshot(string filename) { }
    [Rva(0x6e92780)] [Visual] public static bool Internal_ApplicationWantsToQuit() { return default; }
    [Rva(0x6e926c0)] [Visual] public static void Internal_ApplicationQuit() { }
    [Rva(0x6e92720)] [Visual] public static void Internal_ApplicationUnload() { }
    [Rva(0x6e929c0)] [Visual] public static void InvokeOnBeforeRender() { }
    [Rva(0x6e92960)] [Visual] public static void InvokeFocusChanged(bool focus) { }
    [Rva(0x6e92900)] [Visual] public static void InvokeDeepLinkActivated(string url) { }
    [Rva(0x6e92f00)] [Visual] public static void RegisterLogCallback(LogCallback handler) { }
    [Rva(0x6e92ab0)] [Visual] public static void RegisterLogCallback(LogCallback handler, bool threaded) { }
    protected Application() { } // Placeholder: for subclasses and for loading snapshots

    public delegate void LowMemoryCallback();

    public delegate void LogCallback(string condition, string stackTrace, LogType type);
}
